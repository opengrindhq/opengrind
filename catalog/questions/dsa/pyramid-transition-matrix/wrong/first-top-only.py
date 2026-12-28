def pyramid_transition(bottom: str, allowed: list[str]) -> bool:
    # Wrong on purpose: each pair gets the first block allowed on it, and the choice is never revisited.
    tops = {}
    for pattern in allowed:
        tops.setdefault(pattern[:2], pattern[2])
    pyramid = [list(bottom)]  # the rows built so far, the bottom one first
    while len(pyramid[-1]) > 1:
        row = pyramid[-1]
        above = []
        pyramid.append(above)
        for i in range(len(row) - 1):
            pair = row[i] + row[i + 1]
            if pair not in tops:
                return False
            block = tops[pair]
            above.append(block)
    return True
