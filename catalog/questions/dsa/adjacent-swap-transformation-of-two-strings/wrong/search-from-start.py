def adjacent_swap_path(source: str, target: str) -> list[str]:
    # Wrong on purpose: the needed letter is searched for from the start of the string, not from the current position.
    if sorted(source) != sorted(target):
        return []
    s = list(source)
    states = [source]
    for i, ch in enumerate(target):
        j = s.index(ch)
        while j > i:
            s[j - 1], s[j] = s[j], s[j - 1]
            j -= 1
            states.append("".join(s))
    return states
