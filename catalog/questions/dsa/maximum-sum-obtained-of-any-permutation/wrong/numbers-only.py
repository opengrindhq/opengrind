def max_sum_range_query(nums: list[int], requests: list[list[int]]) -> int:
    # Wrong on purpose: the numbers are put largest first, but the counts stay in position order.
    n = len(nums)
    change = [0] * (n + 1)
    for start, end in requests:
        change[start] += 1
        change[end + 1] -= 1
    counts = []
    running = 0
    for i in range(n):
        running += change[i]
        counts.append(running)
    values = sorted(nums, reverse=True)
    return sum(v * c for v, c in zip(values, counts)) % (10**9 + 7)
