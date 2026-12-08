MOD = 1_000_000_007


def count_gapped_combinations(coins: list[int], target: int, gap: int) -> int:
    c = sorted(coins)
    n = len(c)
    # prefix[j][t]: ways to reach t using only the first j coins, obeying the gap rule
    prefix = [[0] * (target + 1) for _ in range(n + 1)]
    prefix[0][0] = 1
    for i in range(n):
        ci = c[i]
        # m counts the coins at least gap smaller than ci: those are the only ones allowed with ci
        m = 0
        while m < n and c[m] <= ci - gap:
            m += 1
        # row[s]: ways to reach s whose largest coin is ci
        row = [0] * (target + 1)
        for s in range(ci, target + 1):
            row[s] = (prefix[m][s - ci] + row[s - ci]) % MOD
        prefix[i + 1] = [(prefix[i][s] + row[s]) % MOD for s in range(target + 1)]
    return prefix[n][target] % MOD
