def num_rolls_to_target(n, k, target):
    MOD = 1_000_000_007
    # cur[s] is the number of ways the dice so far can show a total of s. With no dice, only 0 is possible.
    cur = [0] * (target + 1)
    cur[0] = 1
    for d in range(1, n + 1):
        prev = cur
        # prefix[i] is the sum of the first i entries of prev.
        prefix = [0] * (target + 2)
        for s in range(target + 1):
            prefix[s + 1] = (prefix[s] + prev[s]) % MOD
        cur = [0] * (target + 1)
        for s in range(target + 1):
            # The last die shows 1 to k, so the dice before it made a total from low to s - 1.
            low = max(0, s - k)
            cur[s] = (prefix[s] - prefix[low]) % MOD
    return cur[target]
