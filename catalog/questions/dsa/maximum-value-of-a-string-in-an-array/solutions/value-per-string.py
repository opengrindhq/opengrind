def maximum_value(strs: list[str]) -> int:
    best = 0
    for s in strs:
        value = 0
        for c in s:
            if c < "0" or c > "9":
                value = len(s)  # a letter: the length rule, whatever came before
                break
            value = value * 10 + int(c)
        best = max(best, value)
    return best
