def pretty_print(text: str) -> list[str]:
    lines = []
    depth = 0
    pending = ''
    for ch in text:
        if ch in '{[':
            lines.append('    ' * depth + pending + ch)
            depth += 1
            pending = ''
        elif ch in '}]':
            # The closing bracket waits in pending, so it prints one level shallower.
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
