def sum_distance(nums, s, d):
    n = len(nums)
    order = sorted(range(n), key=lambda i: nums[i])
    at = [nums[i] for i in order]  # where each robot is, from left to right
    way = [1 if s[i] == "R" else -1 for i in order]
    t = 0
    while t < d:
        # Only neighbours that face each other can meet, and they close in at 2 units a second.
        wait = d - t
        for i in range(n - 1):
            if way[i] > way[i + 1]:
                wait = min(wait, (at[i + 1] - at[i]) / 2)
        for i in range(n):
            at[i] += way[i] * wait
        for i in range(n - 1):
            if at[i] == at[i + 1]:
                way[i], way[i + 1] = -1, 1  # they met, so both turn around
        t += wait

    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            total += int(at[j]) - int(at[i])
    return total % (10**9 + 7)
