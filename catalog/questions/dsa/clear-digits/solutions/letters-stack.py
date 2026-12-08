def clear_digits(s: str) -> str:
    standing = []
    for ch in s:
        if ch.isdigit():
            standing.pop()
        else:
            standing.append(ch)
    return "".join(standing)
