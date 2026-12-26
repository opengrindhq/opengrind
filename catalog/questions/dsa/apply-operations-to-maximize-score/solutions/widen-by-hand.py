def prime_scores(values):
    top = max(values)
    omega = [0] * (top + 1)
    for p in range(2, top + 1):
        if omega[p] == 0:
            for m in range(p, top + 1, p):
                omega[m] += 1
    return [omega[v] for v in values]


def maximum_score(nums, k):
    MOD = 10**9 + 7
    n = len(nums)
    score = prime_scores(nums)

    times = [0] * n
    for i in range(n):
        lo = i
        while lo > 0 and score[lo - 1] < score[i]:
            lo -= 1
        hi = i
        while hi < n - 1 and score[hi + 1] <= score[i]:
            hi += 1
        starts = i - lo + 1
        ends = hi - i + 1
        blocks = starts * ends  # any start goes with any end
        times[i] = blocks

    result = 1
    remaining = k
    for i in sorted(range(n), key=lambda j: -nums[j]):
        if remaining == 0:
            break
        take = min(remaining, times[i])
        result = result * pow(nums[i], take, MOD) % MOD
        remaining -= take
    return result
