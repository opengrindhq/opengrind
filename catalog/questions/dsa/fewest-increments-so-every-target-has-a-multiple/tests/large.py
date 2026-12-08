"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_numbers(rng):
    return {
        "nums": [rng.int(1, 10_000) for _ in range(N)],
        "target": [rng.int(1, 10_000) for _ in range(4)],
    }


def prime_targets(rng):
    # Four large primes near the top of the range: no two of them share a multiple close by, so the
    # answer has to be paid for in several places at once.
    return {
        "nums": [rng.int(1, 10_000) for _ in range(N)],
        "target": [9973, 9967, 9949, 9941],
    }


def small_values(rng):
    # Small numbers repeat a lot, and the targets are close together, so several numbers are near a
    # multiple of each target.
    return {
        "nums": [rng.int(1, 40) for _ in range(N)],
        "target": [rng.int(20, 60) for _ in range(4)],
    }
