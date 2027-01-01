MOD = 1_000_000_007


def count_gapped_combinations(coins: list[int], target: int, gap: int) -> int:
    c = sorted(coins)
    n = len(c)
    # prefix[j][t]: ways to reach t using only the first j coins, obeying the gap rule
    prefix = [[0] * (target + 1) for _ in range(n + 1)]
    prefix[0][0] = 1
    for i in range(n):
        ci = c[i]
        # Wrong on purpose: only the next smaller coin is checked, and every coin below it is allowed.
        m = i
        if i > 0 and ci - c[i - 1] < gap:
            m = i - 1
        # row[s]: ways to reach s whose largest coin is ci
        row = [0] * (target + 1)
        prefix[i + 1] = list(prefix[i])
        for s in range(ci, target + 1):
            left = s - ci
            smaller = prefix[m][left]  # one ci, then only coins far enough below it
            again = row[left]  # one ci, and ci is still the largest of the rest
            row[s] = (smaller + again) % MOD
            without = prefix[i][s]  # no ci at all
            total = (without + row[s]) % MOD
            prefix[i + 1][s] = total
    return prefix[n][target]
