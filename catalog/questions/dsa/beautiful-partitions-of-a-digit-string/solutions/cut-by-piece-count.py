MOD = 10**9 + 7
PRIME_DIGITS = "2357"


def beautiful_partitions(s: str, k: int, min_length: int) -> int:
    n = len(s)
    # ways[i]: ways to split the first i digits into the pieces counted so far.
    ways = [0] * (n + 1)
    ways[0] = 1
    for _ in range(k):
        # prefix[i]: the sum of ways[a] over starts a < i whose digit is prime.
        prefix = [0] * (n + 1)
        for a in range(n):
            add = ways[a] if s[a] in PRIME_DIGITS else 0
            prefix[a + 1] = (prefix[a] + add) % MOD
        nxt = [0] * (n + 1)
        for i in range(min_length, n + 1):
            if s[i - 1] not in PRIME_DIGITS:
                # starts a with a <= i - min_length, so the piece is long enough
                nxt[i] = prefix[i - min_length + 1]
        ways = nxt
    return ways[n]
