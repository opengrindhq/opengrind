def process_string(s: str) -> str:
    # Wrong on purpose: a hash copies the whole input string, not the result built so far.
    result = []
    for ch in s:
        if ch == '*':
            if result:
                result.pop()
        elif ch == '#':
            result.extend(s)
        elif ch == '%':
            result.reverse()
        else:
            result.append(ch)
    return ''.join(result)
