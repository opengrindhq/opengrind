def busiest_points(entries: list[int], exits: list[int]) -> list[int]:
    best = -1
    result = []
    for t in range(max(exits) + 1):
        count = 0
        for start, end in zip(entries, exits):
            if start <= t <= end:
                count += 1
        if count > best:
            best = count
            result = [t]
        elif count == best:
            result.append(t)
    return result
