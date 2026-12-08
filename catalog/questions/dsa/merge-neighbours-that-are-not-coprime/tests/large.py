"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def prime_runs(rng):
    # Primes up to the value limit, each repeated one to three times in a row, so each run collapses to one prime.
    sieve = [True] * (N + 1)
    sieve[0] = sieve[1] = False
    for i in range(2, 317):
        if sieve[i]:
            for j in range(i * i, N + 1, i):
                sieve[j] = False
    primes = [i for i in range(2, N + 1) if sieve[i]]
    nums = []
    while len(nums) < N:
        p = primes[rng.int(0, len(primes) - 1)]
        nums.extend([p] * rng.int(1, 3))
    return {"nums": nums[:N]}


def same_run(rng):
    # Every value equal: each merge is with a neighbour, so a rebuild after every merge is quadratic.
    return {"nums": [2] * N}


def consecutive(rng):
    # Consecutive whole numbers are always coprime neighbours, so nothing merges.
    return {"nums": list(range(1, N + 1))}
