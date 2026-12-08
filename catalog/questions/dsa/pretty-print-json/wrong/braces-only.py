def pretty_print(text: str) -> list[str]:
    # Wrong on purpose: only curly braces nest, so square brackets are treated as plain text.
    lines = []
    depth = 0
    pending = ''
    for ch in text:
        if ch == '{':
            lines.append('    ' * depth + pending + ch)
            depth += 1
            pending = ''
        elif ch == '}':
            if pending:
                lines.append('    ' * depth + pending)
            depth -= 1
            pending = ch
        elif ch == ',':
            lines.append('    ' * depth + pending + ',')
            pending = ''
        else:
            pending += ch
    if pending:
        lines.append('    ' * depth + pending)
    return lines
