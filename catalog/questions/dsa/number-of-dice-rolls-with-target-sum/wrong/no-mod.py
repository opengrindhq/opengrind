def num_rolls_to_target(n, k, target):
    # Bug: the count is never reduced modulo 1,000,000,007.
    prev = [0] * (target + 1)
    prev[0] = 1
    for _ in range(n):
        prefix = [0] * (target + 2)
        for s in range(target + 1):
            prefix[s + 1] = prefix[s] + prev[s]
        cur = [0] * (target + 1)
        for s in range(target + 1):
            low = max(0, s - k)
            cur[s] = prefix[s] - prefix[low]
        prev = cur
    return prev[target]
