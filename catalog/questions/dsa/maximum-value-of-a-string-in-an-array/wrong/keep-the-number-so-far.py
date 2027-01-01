def maximum_value(strs: list[str]) -> int:
    # Wrong on purpose: when a letter follows some digits, the number read so far is kept instead of the length.
    best = 0
    for s in strs:
        value = 0
        for c in s:
            if c < "0" or c > "9":
                if value == 0:
                    value = len(s)
                break
            value = value * 10 + int(c)
        best = max(best, value)
    return best
