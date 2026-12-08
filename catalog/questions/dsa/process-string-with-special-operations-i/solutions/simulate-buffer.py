def process_string(s: str) -> str:
    result = []
    for ch in s:
        if ch == '*':
            if result:
                result.pop()
        elif ch == '#':
            result.extend(list(result))
        elif ch == '%':
            result.reverse()
        else:
            result.append(ch)
    return ''.join(result)
