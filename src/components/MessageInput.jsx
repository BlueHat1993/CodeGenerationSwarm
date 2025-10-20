import React, { useState } from 'react'
import Box from '@mui/material/Box'
import TextField from '@mui/material/TextField'
import Button from '@mui/material/Button'
import Select from '@mui/material/Select'
import MenuItem from '@mui/material/MenuItem'
import InputLabel from '@mui/material/InputLabel'
import FormControl from '@mui/material/FormControl'

export default function MessageInput({ onSend, role, setRole, disabled = false }) {
  const [text, setText] = useState('')

  const submit = (e) => {
    e.preventDefault()
    if (!text.trim()) return
    onSend(text)
    setText('')
  }

  return (
    <Box component="form" onSubmit={submit} sx={{ display: 'flex', gap: 2, alignItems: 'center', width: '100%' }}>
      <FormControl size="small" sx={{ minWidth: 100 }}>
        <InputLabel id="role-label">Role</InputLabel>
        <Select
          labelId="role-label"
          value={role}
          label="Role"
          onChange={(e) => setRole(e.target.value)}
          disabled={disabled}
        >
          <MenuItem value="user">user</MenuItem>
        </Select>
      </FormControl>
      <TextField
        size="small"
        fullWidth
        value={text}
        onChange={(e) => setText(e.target.value)}
        placeholder={disabled ? 'Sending...' : 'Type a message...'}
        disabled={disabled}
        autoFocus
        sx={{ flex: 1 }}
      />
      <Button type="submit" variant="contained" color="primary" disabled={disabled} sx={{ minWidth: 90 }}>
        {disabled ? 'Sending...' : 'Send'}
      </Button>
    </Box>
  )
}
