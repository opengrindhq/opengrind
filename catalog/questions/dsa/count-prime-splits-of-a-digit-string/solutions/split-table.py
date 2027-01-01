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
    n = len(s)
    ways = [0] * (n + 1)
    ways[0] = 1
    for end in range(1, n + 1):
        for start in range(end):
            piece = s[start:end]  # the last piece, if the cut before it is at start
            prime = s[start] != '0' and is_prime(int(piece))
            if prime:
                ways[end] += ways[start]
    return ways[n]
