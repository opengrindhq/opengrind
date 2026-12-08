from collections import Counter
from math import comb

MOD = 10**9 + 7


def count_k_subsequences_with_max_beauty(s: str, k: int) -> int:
    counts = sorted(Counter(s).values(), reverse=True)
    if len(counts) < k:
        return 0
    cutoff = counts[k - 1]  # the count of the k-th best letter
    above = [c for c in counts if c > cutoff]  # letters every best choice must use
    ties = sum(1 for c in counts if c == cutoff)  # letters that can fill the remaining places
    need = k - len(above)
    ways = 1
    for c in above:
        ways = ways * c % MOD
    return ways * comb(ties, need) % MOD * pow(cutoff, need, MOD) % MOD
