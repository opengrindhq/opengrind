def max_sum(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    values = nums[:]
    # Make values[i] as large as any moves can, then leave it alone and go on to the next.
    for i in range(k):
        for j in range(i + 1, len(nums)):
            upper, lower = values[i], values[j]
            # One move: values[i] takes every 1 of the pair, values[j] keeps the 1s that both had.
            values[i] = upper | lower
            values[j] = upper & lower
    return sum(x * x for x in values[:k]) % MOD
