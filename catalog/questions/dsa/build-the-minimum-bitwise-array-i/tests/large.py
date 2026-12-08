"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_primes(rng):
    # 100 distinct primes from the whole allowed range, in a random order.
    primes = []
    for n in range(2, 1001):
        is_prime = True
        d = 2
        while d * d <= n:
            if n % d == 0:
                is_prime = False
                break
            d += 1
        if is_prime:
            primes.append(n)
    return {"nums": rng.sample(primes, 100)}


def first_primes(rng):
    # The 100 smallest primes, in increasing order.
    primes = []
    for n in range(2, 1001):
        is_prime = True
        d = 2
        while d * d <= n:
            if n % d == 0:
                is_prime = False
                break
            d += 1
        if is_prime:
            primes.append(n)
    return {"nums": primes[:100]}


def top_primes(rng):
    # The 100 largest primes at most 1000, in decreasing order.
    primes = []
    for n in range(2, 1001):
        is_prime = True
        d = 2
        while d * d <= n:
            if n % d == 0:
                is_prime = False
                break
            d += 1
        if is_prime:
            primes.append(n)
    return {"nums": primes[-100:][::-1]}
