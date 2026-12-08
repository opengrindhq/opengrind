def adjacent_swap_path(source: str, target: str) -> list[str]:
    if sorted(source) != sorted(target):
        return []
    s = list(source)
    states = [source]
    for i, ch in enumerate(target):
        j = s.index(ch, i)
        while j > i:
            s[j - 1], s[j] = s[j], s[j - 1]
            j -= 1
            states.append("".join(s))
    return states
