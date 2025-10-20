import React, { useEffect, useRef } from 'react'
import mermaid from 'mermaid'

export default function MermaidBlock({ chart }) {
  const ref = useRef(null)
  useEffect(() => {
    if (ref.current) {
      try {
        mermaid.init(undefined, ref.current)
      } catch (e) {
        ref.current.innerHTML = `<pre style='color:red'>Mermaid error: ${e.message}</pre>`
      }
    }
  }, [chart])
  return (
    <div className="mermaid-block">
      <div className="mermaid" ref={ref}>{chart}</div>
    </div>
  )
}
