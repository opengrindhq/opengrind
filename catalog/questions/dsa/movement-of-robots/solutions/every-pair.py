def sum_distance(nums, s, d):
    # Walk every robot straight on, as if nobody ever turned around.
    ends = [x + d if c == "R" else x - d for x, c in zip(nums, s)]
    n = len(ends)
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            gap = abs(ends[i] - ends[j])
            total += gap
    return total % (10**9 + 7)
