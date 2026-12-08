"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LIMIT = 10**9


def _smooth(primes):
    # Every number up to LIMIT whose only prime factors are in `primes`, each listed once, at least 2.
    values = [1]
    for p in primes:
        grown = []
        for v in values:
            x = v
            while x <= LIMIT:
                grown.append(x)
                x *= p
        values = grown
    return [v for v in values if v >= 2]


def random_values(rng):
    return {"arr": rng.sample(range(2, LIMIT + 1), N)}


def five_smooth_values(rng):
    return {"arr": rng.sample(_smooth((2, 3, 5)), N)}


def seven_smooth_values(rng):
    return {"arr": rng.sample(_smooth((2, 3, 5, 7)), N)}
