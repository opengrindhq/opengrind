def pyramid_transition(bottom: str, allowed: list[str]) -> bool:
    # Wrong on purpose: each pair gets the first block allowed on it, and the choice is never revisited.
    tops = {}
    for pattern in allowed:
        tops.setdefault(pattern[:2], pattern[2])
    row = bottom
    while len(row) > 1:
        above = []
        for i in range(len(row) - 1):
            if row[i:i + 2] not in tops:
                return False
            above.append(tops[row[i:i + 2]])
        row = "".join(above)
    return True
