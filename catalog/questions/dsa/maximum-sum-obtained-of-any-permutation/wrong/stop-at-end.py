def max_sum_range_query(nums: list[int], requests: list[list[int]]) -> int:
    # Wrong on purpose: a request stops counting at its last position instead of one past it.
    n = len(nums)
    change = [0] * n
    for start, end in requests:
        change[start] += 1
        change[end] -= 1
    counts = []
    running = 0
    for i in range(n):
        running += change[i]
        counts.append(running)
    counts.sort(reverse=True)
    values = sorted(nums, reverse=True)
    return sum(v * c for v, c in zip(values, counts)) % (10**9 + 7)
