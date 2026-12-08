def num_rolls_to_target(n, k, target):
    MOD = 1_000_000_007
    table = [[0] * (target + 1) for _ in range(n + 1)]
    table[0][0] = 1
    for d in range(1, n + 1):
        for s in range(target + 1):
            total = 0
            # Bug: faces are counted from 0, not from 1.
            for face in range(0, min(k, s + 1)):
                total += table[d - 1][s - face]
            table[d][s] = total % MOD
    return table[n][target]
