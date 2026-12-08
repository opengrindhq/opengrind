def expand_pattern(pattern: str) -> list[str]:
    chars = list(pattern)
    out = []

    def go(i: int) -> None:
        if i == len(chars):
            out.append(''.join(chars))
            return
        if chars[i] == '?':
            for digit in '01':
                chars[i] = digit
                go(i + 1)
            chars[i] = '?'
        else:
            go(i + 1)

    go(0)
    return out
