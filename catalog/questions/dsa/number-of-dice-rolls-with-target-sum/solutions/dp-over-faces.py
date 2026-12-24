def num_rolls_to_target(n, k, target):
    MOD = 1_000_000_007
    # table[d][s] is the number of ways d dice can show a total of s.
    table = [[0] * (target + 1) for _ in range(n + 1)]
    table[0][0] = 1
    for d in range(1, n + 1):
        before = table[d - 1]
        for s in range(target + 1):
            # The last die shows a face from 1 to top: no more than k, and no more than the total itself.
            top = min(k, s)
            total = 0
            for face in range(1, top + 1):
                total += before[s - face]
            table[d][s] = total % MOD
    return table[n][target]
