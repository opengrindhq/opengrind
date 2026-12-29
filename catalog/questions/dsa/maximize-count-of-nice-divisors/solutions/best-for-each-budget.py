def max_nice_divisors(prime_factors: int) -> int:
    mod = 10**9 + 7
    # best[b] is the true count for b prime factors, with no remainder taken, so counts can be compared.
    # With none left to share there is one way to go on: stop.
    best = [1]
    for budget in range(1, prime_factors + 1):
        # The first prime takes `power` of the factors. The other primes share what is left: their best is in rests.
        rests = [best[budget - power] for power in range(1, budget + 1)]
        counts = [power * rest for power, rest in enumerate(rests, start=1)]
        most = max(counts)
        best.append(most)
    return best[prime_factors] % mod
