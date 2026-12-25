def number_of_alternating_groups(colors: list[int], k: int) -> int:
    n = len(colors)
    count = 0
    run = 0
    # Walk past the end of the ring too, so the groups that wrap around are seen whole.
    for i in range(n + k - 1):
        tile = i % n
        if i > 0 and colors[tile] != colors[(i - 1) % n]:
            run += 1
        else:
            run = 1
        if i >= k - 1 and run >= k:
            count += 1
    return count
