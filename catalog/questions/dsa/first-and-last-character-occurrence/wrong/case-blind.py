def first_last(s: str, c: str) -> list[int]:
    # Wrong on purpose: ignores case, so A and a count as the same character.
    s = s.lower()
    c = c.lower()
    first = -1
    last = -1
    for i, ch in enumerate(s):
        if ch == c:
            if first < 0:
                first = i
            last = i
    if first < 0:
        return []
    return [first, last]
