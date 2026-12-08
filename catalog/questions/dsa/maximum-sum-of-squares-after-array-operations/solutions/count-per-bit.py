def max_sum(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    # counts[b] is how many numbers have bit b set.
    counts = [sum(1 for x in nums if x >> b & 1) for b in range(30)]
    value = sum(1 << b for b in range(30) if counts[b] > 0)
    # leaving[c] collects the bits that stop fitting once the value index passes c.
    leaving = [0] * (len(nums) + 2)
    for b in range(30):
        if counts[b] > 0:
            leaving[counts[b]] += 1 << b
    total = 0
    for i in range(1, k + 1):
        total += value * value
        value -= leaving[i]
    return total % MOD
