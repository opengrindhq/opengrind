MOD = 10**9 + 7
PRIME_DIGITS = "2357"


def beautiful_partitions(s: str, k: int, min_length: int) -> int:
    # Wrong on purpose: a piece must be longer than min_length, so the start one step closer is dropped.
    n = len(s)
    ways = [0] * (n + 1)
    ways[0] = 1
    for _ in range(k):
        prefix = [0] * (n + 1)
        for a in range(n):
            add = ways[a] if s[a] in PRIME_DIGITS else 0
            prefix[a + 1] = (prefix[a] + add) % MOD
        nxt = [0] * (n + 1)
        for i in range(min_length + 1, n + 1):
            if s[i - 1] not in PRIME_DIGITS:
                nxt[i] = prefix[i - min_length]
        ways = nxt
    return ways[n]
