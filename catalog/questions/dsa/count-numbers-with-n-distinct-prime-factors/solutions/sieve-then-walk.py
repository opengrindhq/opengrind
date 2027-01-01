def count_with_prime_factors(lows: list[int], highs: list[int], counts: list[int]) -> list[int]:
    limit = max(highs)
    distinct = [0] * (limit + 1)
    for p in range(2, limit + 1):
        hits = distinct[p]  # how many smaller primes divide p
        if hits == 0:
            for m in range(p, limit + 1, p):
                distinct[m] += 1
    answer = []
    for i in range(len(lows)):
        matches = 0
        for x in range(lows[i], highs[i] + 1):
            if distinct[x] == counts[i]:
                matches += 1
        answer.append(matches)
    return answer
