def max_sum_range_query(nums: list[int], requests: list[list[int]]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    counts = [0] * n  # how many requests cover each position
    for start, end in requests:
        for position in range(start, end + 1):
            counts[position] += 1
    busiest = sorted(counts, reverse=True)  # the same counts, largest first
    values = sorted(nums, reverse=True)
    total = 0
    for i in range(n):
        value = values[i]
        count = busiest[i]
        product = value * count
        total = (total + product) % MOD
    return total
