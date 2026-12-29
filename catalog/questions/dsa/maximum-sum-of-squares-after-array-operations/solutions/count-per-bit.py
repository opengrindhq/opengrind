def max_sum(nums: list[int], k: int) -> int:
    MOD = 10**9 + 7
    # counts[b] is how many numbers have bit b set.
    counts = [sum(1 for x in nums if x >> b & 1) for b in range(30)]
    value = sum(1 << b for b in range(30) if counts[b] > 0)
    # leaving[c] adds up the bits that exactly c numbers have: value c is the last one to hold them.
    leaving = [0] * (len(nums) + 2)
    for b in range(30):
        if counts[b] > 0:
            leaving[counts[b]] += 1 << b
    total = 0
    for i in range(1, k + 1):
        best = value  # the i-th largest value: every bit that at least i numbers have
        square = best * best
        total += square
        value -= leaving[i]
    return total % MOD
