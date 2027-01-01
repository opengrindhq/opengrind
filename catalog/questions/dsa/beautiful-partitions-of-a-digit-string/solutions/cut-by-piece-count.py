MOD = 10**9 + 7
PRIME_DIGITS = "2357"


def beautiful_partitions(s: str, k: int, min_length: int) -> int:
    n = len(s)
    # ways[i]: ways to split the first i digits into the pieces counted so far.
    uncut = [1] + [0] * n
    ways = uncut
    for piece in range(1, k + 1):
        before = ways
        # prefix[i]: the sum of before[start] over starts below i whose digit is prime.
        prefix = [0] * (n + 1)
        for start in range(n):
            add = before[start] if s[start] in PRIME_DIGITS else 0
            prefix[start + 1] = (prefix[start] + add) % MOD
        ways = [0] * (n + 1)
        for end in range(min_length, n + 1):
            if s[end - 1] not in PRIME_DIGITS:
                # A later start would leave this piece shorter than min_length.
                last_start = end - min_length
                total = prefix[last_start + 1]
                ways[end] = total
    return ways[n]
