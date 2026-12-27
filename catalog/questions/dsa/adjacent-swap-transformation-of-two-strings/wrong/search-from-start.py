def adjacent_swap_path(source: str, target: str) -> list[str]:
    # Wrong on purpose: the search for the needed letter begins at position 0, not at the position being fixed.
    if sorted(source) != sorted(target):
        return []
    s = list(source)
    states = [source]
    for i, ch in enumerate(target):
        found = s.index(ch)
        j = found
        while j > i:
            s[j - 1], s[j] = s[j], s[j - 1]
            j -= 1
            states.append("".join(s))
    return states
