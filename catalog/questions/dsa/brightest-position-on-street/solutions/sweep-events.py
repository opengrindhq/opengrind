def brightest_position(positions: list[int], ranges: list[int]) -> int:
    changes: dict[int, int] = {}
    for p, r in zip(positions, ranges):
        first = p - r
        dark = p + r + 1  # the last lit spot still counts, so go one past it
        changes[first] = changes.get(first, 0) + 1
        changes[dark] = changes.get(dark, 0) - 1
    count = 0
    best = -1
    answer = 0
    for x in sorted(changes):
        change = changes[x]
        count += change
        if count > best:  # a tie keeps the smaller spot
            best = count
            answer = x
    return answer
