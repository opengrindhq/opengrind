def max_increasing_groups(usage_limits: list[int]) -> int:
    best = 0
    for count in range(1, len(usage_limits) + 1):
        left = usage_limits[:]  # uses each number still has
        built = []
        for size in range(count, 0, -1):  # the longest group first
            ready = [number for number in range(len(left)) if left[number] > 0]
            if len(ready) < size:
                break
            ready.sort(key=lambda number: -left[number])  # most uses left first
            group = ready[:size]
            for number in group:
                left[number] -= 1
            built.append(group)
        if len(built) < count:
            break
        best = count
    return best
