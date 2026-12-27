def pretty_print(text: str) -> list[str]:
    # Wrong on purpose: a closing bracket is printed the moment it is read, so a comma after it is left on its own line.
    lines = []
    depth = 0
    pending = ''
    for ch in text:
        if ch in '{[':
            lines.append('    ' * depth + pending + ch)
            depth += 1
            pending = ''
        elif ch in '}]':
            if pending:
                lines.append('    ' * depth + pending)
            depth -= 1
            lines.append('    ' * depth + ch)
            pending = ''
        elif ch == ',':
            lines.append('    ' * depth + pending + ',')
            pending = ''
        else:
            pending += ch
    if pending:
        lines.append('    ' * depth + pending)
    return lines
