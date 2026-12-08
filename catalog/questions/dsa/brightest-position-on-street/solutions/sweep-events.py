def brightest_position(positions: list[int], ranges: list[int]) -> int:
    changes: dict[int, int] = {}
    for p, r in zip(positions, ranges):
        changes[p - r] = changes.get(p - r, 0) + 1
        changes[p + r + 1] = changes.get(p + r + 1, 0) - 1
    count = 0
    best = -1
    answer = 0
    for x in sorted(changes):
        count += changes[x]
        if count > best:
            best = count
            answer = x
    return answer
