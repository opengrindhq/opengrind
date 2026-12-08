def count_with_prime_factors(lows: list[int], highs: list[int], counts: list[int]) -> list[int]:
    # Wrong on purpose: counts each prime once per time it divides the number, so 8 has three.
    limit = 10000
    total = [0] * (limit + 1)
    for p in range(2, limit + 1):
        if all(p % q for q in range(2, int(p ** 0.5) + 1)):
            pk = p
            while pk <= limit:
                for m in range(pk, limit + 1, pk):
                    total[m] += 1
                pk *= p
    rows = 16
    prefix = [[0] * (limit + 1) for _ in range(rows)]
    for x in range(1, limit + 1):
        for k in range(rows):
            prefix[k][x] = prefix[k][x - 1]
        prefix[total[x]][x] += 1
    return [prefix[n][b] - prefix[n][a - 1] for a, b, n in zip(lows, highs, counts)]
