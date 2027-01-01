MOD = 10**9 + 7


def count_di_permutations(s: str) -> int:
    # Wrong on purpose: for a fall it adds only the ranks above j and leaves out rank j itself.
    ways = [1]
    for c in s:
        m = len(ways)
        if c == "I":
            ways = [sum(ways[:j]) % MOD for j in range(m + 1)]
        else:
            ways = [sum(ways[j + 1:]) % MOD for j in range(m + 1)]
    return sum(ways) % MOD
