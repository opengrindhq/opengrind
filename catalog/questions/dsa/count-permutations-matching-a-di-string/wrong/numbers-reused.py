MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    # Wrong on purpose: it counts by the last number itself and forgets which numbers are already used.
    size = len(s) + 1
    ways = [1] * size
    for c in s:
        if c == "I":
            ways = [sum(ways[:v]) % MOD for v in range(size)]
        else:
            ways = [sum(ways[v + 1:]) % MOD for v in range(size)]
    return sum(ways) % MOD
