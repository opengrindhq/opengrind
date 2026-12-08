def max_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: a bit counts toward the i-th value only when more than i numbers have it.
    MOD = 10**9 + 7
    counts = [sum(1 for x in nums if x >> b & 1) for b in range(30)]
    total = 0
    for i in range(1, k + 1):
        value = sum(1 << b for b in range(30) if counts[b] > i)
        total += value * value
    return total % MOD
