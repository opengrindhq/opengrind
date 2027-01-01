MOD = 10**9 + 7
PRIME_DIGITS = "2357"


def beautiful_partitions(s: str, k: int, min_length: int) -> int:
    n = len(s)
    # ways[i]: ways to split the first i digits into the pieces counted so far.
    uncut = [1] + [0] * n
    ways = uncut
    for piece in range(1, k + 1):
        before = ways
        ways = [0] * (n + 1)
        # This many pieces can't end before piece * min_length digits.
        for end in range(piece * min_length, n + 1):
            last_digit = s[end - 1]
            last_start = end - min_length
            total = 0
            if last_digit not in PRIME_DIGITS:
                for start in range(last_start + 1):
                    if s[start] in PRIME_DIGITS:
                        total += before[start]
            ways[end] = total % MOD
    return ways[n]
