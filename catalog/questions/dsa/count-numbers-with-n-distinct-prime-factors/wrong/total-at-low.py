def count_with_prime_factors(lows: list[int], highs: list[int], counts: list[int]) -> list[int]:
    limit = 10000
    distinct = [0] * (limit + 1)
    for p in range(2, limit + 1):
        if distinct[p] == 0:
            for m in range(p, limit + 1, p):
                distinct[m] += 1
    # prefix[k][x] is how many numbers in 1..x have exactly k distinct prime factors.
    prefix = [[0] * (limit + 1) for _ in range(11)]
    for x in range(1, limit + 1):
        for k in range(11):
            prefix[k][x] = prefix[k][x - 1]
        prefix[distinct[x]][x] += 1
    # Wrong on purpose: the total at a includes a itself.
    return [prefix[n][b] - prefix[n][a] for a, b, n in zip(lows, highs, counts)]
