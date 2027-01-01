from collections import Counter

MOD = 10**9 + 7


def count_k_subsequences_with_max_beauty(s: str, k: int) -> int:
    freq = dict(sorted(Counter(s).items()))
    counts = sorted(freq.values(), reverse=True)
    if len(counts) < k:
        return 0
    cutoff = counts[k - 1]  # the count of the k-th best letter
    ways = 1
    above = 0
    ties = 0
    for letter, count in freq.items():
        if count > cutoff:  # every best choice uses this letter
            ways = ways * count % MOD
            above += 1
        elif count == cutoff:  # this letter may fill one of the remaining places
            ties += 1
    need = k - above
    # choose[i][j]: the ways to take j of the first i tied letters.
    choose = [[1] + [0] * need for _ in range(ties + 1)]
    for i in range(1, ties + 1):
        for j in range(1, min(i, need) + 1):
            leave = choose[i - 1][j]
            take = choose[i - 1][j - 1]
            choose[i][j] = (leave + take) % MOD
    sets = choose[ties][need]
    power = pow(cutoff, need, MOD)  # each tied letter taken can sit at any of its positions
    return ways * sets % MOD * power % MOD
