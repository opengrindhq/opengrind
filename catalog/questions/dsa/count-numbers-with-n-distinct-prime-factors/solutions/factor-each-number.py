def distinct_primes(x: int) -> int:
    count = 0
    rest = x
    d = 2
    while d * d <= rest:
        if rest % d == 0:
            count += 1
            while rest % d == 0:
                rest //= d
        d += 1
    # Nothing up to the square root of what is left divides it, so it is 1 or one last prime.
    if rest > 1:
        count += 1
    return count


def count_with_prime_factors(lows: list[int], highs: list[int], counts: list[int]) -> list[int]:
    answer = []
    for i in range(len(lows)):
        matches = 0
        for x in range(lows[i], highs[i] + 1):
            if distinct_primes(x) == counts[i]:
                matches += 1
        answer.append(matches)
    return answer
