def max_sum_range_query(nums: list[int], requests: list[list[int]]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    # Marks where each request starts (+1) and where it stops (-1, one past its end).
    change = [0] * (n + 1)
    for start, end in requests:
        change[start] += 1
        change[end + 1] -= 1
    # Running total gives how many requests cover each position.
    counts = []
    running = 0
    for i in range(n):
        running += change[i]
        counts.append(running)
    counts.sort(reverse=True)
    values = sorted(nums, reverse=True)
    total = sum(v * c for v, c in zip(values, counts))
    return total % MOD
