def brightest_position(positions: list[int], ranges: list[int]) -> int:
    # Wrong on purpose: a lamp goes dark at its last lit spot, so a lamp that ends where another starts is removed first.
    events = []
    for p, r in zip(positions, ranges):
        events.append((p - r, 1))
        events.append((p + r, -1))
    events.sort()
    count = 0
    best = -1
    answer = 0
    for x, delta in events:
        count += delta
        if count > best:
            best = count
            answer = x
    return answer
