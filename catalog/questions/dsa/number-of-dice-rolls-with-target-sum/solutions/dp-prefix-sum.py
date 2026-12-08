def num_rolls_to_target(n, k, target):
    MOD = 1_000_000_007
    # prev[s] is the number of ways the dice so far can show a total of s.
    prev = [0] * (target + 1)
    prev[0] = 1
    for _ in range(n):
        # prefix[i] is the sum of prev[0] to prev[i - 1].
        prefix = [0] * (target + 2)
        for s in range(target + 1):
            prefix[s + 1] = (prefix[s] + prev[s]) % MOD
        cur = [0] * (target + 1)
        for s in range(target + 1):
            # The last die showed a face from 1 to k, so the previous total was between s - k and s - 1.
            low = max(0, s - k)
            cur[s] = (prefix[s] - prefix[low]) % MOD
        prev = cur
    return prev[target]
