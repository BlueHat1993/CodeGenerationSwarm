import React, { useEffect, useRef } from 'react'
import dayjs from 'dayjs'
import MermaidBlock from './MermaidBlock'
import ErrorBoundary from './ErrorBoundary'
import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'

// Avatar Component
function Avatar({ role }) {
  const icons = {
    user: '🧑',
    assistant: '🤖',
    planner: '📋',
    coder: '💻',
    reviewer: '🔍',
    tester: '🧪',
    finalapprover: '✅',
    system: '⚙️'
  }
  const ch = icons[role] || (role ? role.charAt(0).toUpperCase() : '?')
  return <div className="avatar">{ch}</div>
}

// Renders plain text or code/mermaid blocks
function renderContent(content) {
  if (!content) return null

  // Match mermaid block
  const mermaidMatch = content.match(/```mermaid\s*([\s\S]+?)```/)
  if (mermaidMatch) {
    return <MermaidBlock chart={mermaidMatch[1]} />
  }

  // Match code block
  const codeMatch = content.match(/```(\w+)?\s*([\s\S]+?)```/)
  if (codeMatch) {
    const lang = codeMatch[1] || 'text'
    return (
      <pre className={`code-block lang-${lang}`}>
        <code>{codeMatch[2]}</code>
      </pre>
    )
  }

  // Default: plain text
  return <span>{content}</span>
}

// Individual message group (per role)
function MessageGroup({ group }) {
  const role = group.role
  const isUser = role === 'user'
  return (
    <Stack direction="row" spacing={2} alignItems="flex-start" justifyContent={isUser ? 'flex-end' : 'flex-start'} sx={{ mb: 2 }}>
      {!isUser && <Avatar role={role} />}
      <Stack sx={{ maxWidth: '75%' }}>
        {group.messages.map((m, idx) => (
          <Box
            key={idx}
            sx={{
              bgcolor: isUser ? 'primary.main' : 'grey.900',
              color: isUser ? 'primary.contrastText' : 'grey.100',
              borderRadius: 2,
              px: 2,
              py: 1.5,
              mb: 1,
              boxShadow: 1,
              alignSelf: isUser ? 'flex-end' : 'flex-start',
            }}
          >
            <Stack direction="row" alignItems="center" spacing={1} sx={{ mb: 0.5 }}>
              <Typography variant="subtitle2" color={isUser ? 'inherit' : 'primary'} fontWeight={600}>
                {m.from || role}
              </Typography>
              <Typography variant="caption" color="text.secondary">
                {dayjs().format('HH:mm')}
              </Typography>
            </Stack>
            <Box className="message-content">{renderContent(m.content)}</Box>
          </Box>
        ))}
      </Stack>
      {isUser && <Avatar role={role} />}
    </Stack>
  )
}

// ✅ Main Component
export default function MessageList({ groups = [], isLoading, error }) {
  const listRef = useRef(null)
  useEffect(() => {
    if (listRef.current) {
      listRef.current.scrollTop = listRef.current.scrollHeight
    }
  }, [groups, isLoading, error])
  return (
    <Box ref={listRef} sx={{ flex: 1, overflowY: 'auto', px: 0, py: 1 }}>
      {groups.map((g, i) => (
        <ErrorBoundary key={i}>
          <MessageGroup group={g} />
        </ErrorBoundary>
      ))}
      {isLoading && (
        <Typography variant="body2" color="text.secondary" sx={{ mt: 2, textAlign: 'center' }}>
          Sending... ⏳
        </Typography>
      )}
      {error && (
        <Typography variant="body2" color="error" sx={{ mt: 2, textAlign: 'center' }}>
          {error}
        </Typography>
      )}
    </Box>
  )
}

