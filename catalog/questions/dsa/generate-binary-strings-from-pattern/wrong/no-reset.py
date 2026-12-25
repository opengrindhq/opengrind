def expand_pattern(pattern: str) -> list[str]:
    # Wrong on purpose: the question mark is never written back, so a later try takes the old digit for a fixed one.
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
        else:
            go(i + 1)

    go(0)
    return out
