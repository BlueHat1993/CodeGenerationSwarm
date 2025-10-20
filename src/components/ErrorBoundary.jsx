import React from 'react'

export default class ErrorBoundary extends React.Component {
  constructor(props) {
    super(props)
    this.state = { hasError: false }
  }
  static getDerivedStateFromError(error) {
    return { hasError: true }
  }
  componentDidCatch(error, info) {
    // log error if needed
  }
  render() {
    if (this.state.hasError) {
      return <div style={{color:'red',padding:'8px'}}>Message rendering error.</div>
    }
    return this.props.children
  }
}
