def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    MOD = 10 ** 9 + 7
    # ways[j][k]: sets of the crimes so far that need at most j members and earn at least k.
    # Before any crime there is only the empty set, which earns 0.
    ways = [[1] + [0] * min_profit for _ in range(n + 1)]
    for i in range(len(group)):
        g, p = group[i], profit[i]
        # Going down in j: row j - g has not been changed for this crime yet, so no set takes it twice.
        for j in range(n, g - 1, -1):
            left = j - g
            leave = ways[j]
            # Once this crime is taken, the rest must earn k - p. Below 0 there is nothing more to earn.
            take = [ways[left][max(0, k - p)] for k in range(min_profit + 1)]
            ways[j] = [(leave[k] + take[k]) % MOD for k in range(min_profit + 1)]
    return ways[n][min_profit]
