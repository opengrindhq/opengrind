def distinct_primes(x: int) -> int:
    count = 0
    d = 2
    while d * d <= x:
        if x % d == 0:
            count += 1
            while x % d == 0:
                x //= d
        d += 1
    if x > 1:
        count += 1
    return count


def count_with_prime_factors(lows: list[int], highs: list[int], counts: list[int]) -> list[int]:
    result = []
    for a, b, n in zip(lows, highs, counts):
        result.append(sum(1 for x in range(a, b + 1) if distinct_primes(x) == n))
    return result
