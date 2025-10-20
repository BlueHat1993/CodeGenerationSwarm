import React, { useState, useMemo } from 'react'
import MessageList from './components/MessageList'
import MessageInput from './components/MessageInput'
import ErrorBoundary from './components/ErrorBoundary'
import CircularProgress from '@mui/material/CircularProgress'
import Container from '@mui/material/Container'
import Paper from '@mui/material/Paper'
import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'

// Use Vite dev proxy — avoids CORS/TLS issues in development
const API_URL = '/api/Agents/PythonCodingSwarm'

// initial data structure
const initialData = {
  success: true,
  messageCount: 0,
  messages: [],
  timestamp: null
}

const LOADING_MESSAGES = [
  'Thinking...',
  'Agents are collaborating...',
  'Generating code...',
  'Reviewing logic...',
  'Testing your solution...',
  'Finalizing response...',
  'Almost done...'
]

function App() {
  const [messages, setMessages] = useState(initialData.messages)
  const [role, setRole] = useState('user')
  const [isLoading, setIsLoading] = useState(false)
  const [loadingMsgIdx, setLoadingMsgIdx] = useState(0)
  const [error, setError] = useState(null)

  // --------------------------
  // Send message to API
  // --------------------------
  const handleSend = (text) => {
    if (!text.trim()) return

    const newMsg = { role, content: text, from: role }
    setMessages((m) => [...m, newMsg])
    sendToApi(newMsg)
  }

  // Change loading message every 900ms while loading
  React.useEffect(() => {
    let timer
    if (isLoading) {
      timer = setInterval(() => {
        setLoadingMsgIdx(idx => (idx + 1) % LOADING_MESSAGES.length)
      }, 900)
    } else {
      setLoadingMsgIdx(0)
    }
    return () => timer && clearInterval(timer)
  }, [isLoading])

  const sendToApi = async (message) => {
    try {
      setIsLoading(true)
      setError(null)

      const payload = {
        role: message.role,
        content: message.content,
        provider: 'human'
      }

      const resp = await fetch(API_URL, {
        method: 'POST',
        headers: {
          'Accept': 'application/json',
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
      })

      if (!resp.ok) {
        throw new Error(`API error: ${resp.status} ${resp.statusText}`)
      }

      const text = await resp.text()
      let data
      try {
        data = JSON.parse(text)
      } catch {
        throw new Error('Failed to parse API response as JSON')
      }

      if (data && Array.isArray(data.messages)) {
        // Only append agent (non-user) messages to avoid duplicate user message
        const validMessages = data.messages.filter(
          (m) => m && typeof m === 'object' && m.role && m.content && !(m.role === message.role && m.content === message.content)
        )

        if (validMessages.length === 0) {
          console.warn('No valid messages found in API response:', data.messages)
          throw new Error('No valid messages returned by API')
        }

        // Stream agent responses one by one
        let i = 0
        function streamNext() {
          if (i < validMessages.length) {
            const msg = validMessages[i]
            setMessages((m) => [...m, msg])
            i++
            setTimeout(streamNext, 700)
          }
        }
        streamNext()
      } else {
        throw new Error('API response missing messages array')
      }
    } catch (err) {
      console.error(err)
      setError(err.message)
      setMessages((m) => [
        ...m,
        { role: 'system', content: `❌ ${err.message}`, from: 'system' }
      ])
    } finally {
      setIsLoading(false)
    }
  }

  // --------------------------
  // Group messages by role
  // --------------------------
  const grouped = useMemo(() => {
    if (!Array.isArray(messages)) return []

    const groups = []
    let current = null

    for (const msg of messages) {
      if (!msg || typeof msg !== 'object') continue

      // fallback if API sends placeholders like "string"
      const role =
        msg.role && msg.role !== 'string' ? msg.role : 'assistant'
      const content =
        msg.content && msg.content !== 'string'
          ? msg.content
          : '(no content)'
      const safeMsg = { ...msg, role, content }

      if (!current || current.role !== role) {
        current = { role, messages: [safeMsg] }
        groups.push(current)
      } else {
        current.messages.push(safeMsg)
      }
    }

    return groups
  }, [messages])

  // --------------------------
  // Render UI
  // --------------------------
  return (
    <Container maxWidth="sm" sx={{ minHeight: '100vh', display: 'flex', alignItems: 'center', justifyContent: 'center', bgcolor: 'background.default' }}>
      <Paper elevation={8} sx={{ width: '100%', minHeight: 600, borderRadius: 4, display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
        <Box sx={{ p: 3, bgcolor: 'primary.main', color: 'primary.contrastText', textAlign: 'center' }}>
          <Typography variant="h5" fontWeight={700} letterSpacing={1}>
            Autogen .NET Coding Swarm
          </Typography>
        </Box>
        <Box sx={{ flex: 1, display: 'flex', flexDirection: 'column', bgcolor: 'background.paper' }}>
          <ErrorBoundary>
            <MessageList
              groups={grouped}
              isLoading={isLoading}
              error={error}
            />
            {isLoading && (
              <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', py: 4 }}>
                <CircularProgress color="primary" sx={{ mb: 2 }} />
                <Typography variant="body1" color="text.secondary" fontWeight={500}>
                  {LOADING_MESSAGES[loadingMsgIdx]}
                </Typography>
              </Box>
            )}
            <Box sx={{ borderTop: 1, borderColor: 'divider', bgcolor: 'background.paper', p: 2 }}>
              <MessageInput
                onSend={handleSend}
                role={role}
                setRole={setRole}
                disabled={isLoading}
              />
            </Box>
          </ErrorBoundary>
        </Box>
      </Paper>
    </Container>
  )
}

export default App
