"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def is_prime(n):
    # Miller-Rabin with four bases, which is exact for every number below 3,215,031,751.
    if n < 2:
        return False
    for p in (2, 3, 5, 7, 11, 13):
        if n % p == 0:
            return n == p
    d, s = n - 1, 0
    while d % 2 == 0:
        d //= 2
        s += 1
    for a in (2, 3, 5, 7):
        x = pow(a, d, n)
        if x in (1, n - 1):
            continue
        for _ in range(s - 1):
            x = x * x % n
            if x == n - 1:
                break
        else:
            return False
    return True


def random_primes(rng):
    # Primes spread across the whole range, with some repeats.
    nums = []
    while len(nums) < 100:
        c = rng.int(2, 10**9)
        if is_prime(c):
            nums.append(c)
    return {"nums": nums}


def long_run_primes(rng):
    # Primes that end in a long block of ones, so the answer is far from the prime itself.
    nums = []
    while len(nums) < 100:
        high = rng.int(0, 1900)
        c = (high << 19) | ((1 << 19) - 1)
        if c <= 10**9 and is_prime(c):
            nums.append(c)
    return {"nums": nums}


def top_primes(rng):
    # Primes close to the limit, where brute force has to search about half of a billion values.
    nums = []
    while len(nums) < 100:
        c = rng.int(900_000_000, 10**9)
        if is_prime(c):
            nums.append(c)
    return {"nums": nums}


def small_primes(rng):
    # A few small primes, in no particular order.
    small = [p for p in range(2, 100) if is_prime(p)]
    return {"nums": [small[rng.int(0, len(small) - 1)] for _ in range(rng.int(1, 6))]}
