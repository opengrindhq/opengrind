from collections import Counter

MOD = 10**9 + 7


def count_k_subsequences_with_max_beauty(s: str, k: int) -> int:
    # Wrong on purpose: takes the k letters with the largest counts and multiplies their counts,
    # as if the letter at the cut-off were the only one that could fill the last place.
    counts = sorted(Counter(s).values(), reverse=True)
    if len(counts) < k:
        return 0
    ways = 1
    for c in counts[:k]:
        ways = ways * c % MOD
    return ways
