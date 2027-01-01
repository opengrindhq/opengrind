from collections import Counter
from itertools import combinations

MOD = 10**9 + 7


def count_k_subsequences_with_max_beauty(s: str, k: int) -> int:
    freq = dict(sorted(Counter(s).items()))
    if len(freq) < k:
        return 0
    best = 0
    total = 0
    # Every way to pick k different letters.
    for picked in combinations(freq, k):
        sizes = [freq[letter] for letter in picked]
        beauty = 0
        ways = 1
        for size in sizes:
            beauty += size
            ways = ways * size % MOD  # this letter can sit at any of its positions
        if beauty > best:
            best = beauty
            total = ways
        elif beauty == best:
            total = (total + ways) % MOD
    return total
