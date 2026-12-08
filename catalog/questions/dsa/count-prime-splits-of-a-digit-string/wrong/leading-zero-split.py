def is_prime(x: int) -> bool:
    if x < 2:
        return False
    if x % 2 == 0:
        return x == 2
    d = 3
    while d * d <= x:
        if x % d == 0:
            return False
        d += 2
    return True


def count_prime_splits(s: str) -> int:
    # Wrong on purpose: pieces with a leading zero are allowed, so 07 counts as 7.
    n = len(s)
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for start in range(end):
            if is_prime(int(s[start:end])):
                ways[end] += ways[start]
    return ways[n]
