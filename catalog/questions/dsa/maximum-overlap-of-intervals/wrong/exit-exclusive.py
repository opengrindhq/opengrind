def busiest_points(entries: list[int], exits: list[int]) -> list[int]:
    # Wrong on purpose: the exit time is treated as not covered.
    size = max(exits) + 2
    diff = [0] * size
    for start, end in zip(entries, exits):
        diff[start] += 1
        diff[end] -= 1
    best = -1
    count = 0
    result = []
    for t in range(size - 1):
        count += diff[t]
        if count > best:
            best = count
            result = [t]
        elif count == best:
            result.append(t)
    return result
