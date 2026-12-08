"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_pairs(rng):
    # Both lists are random numbers from 1 to 10^8, so most pairs share no leading digit.
    return {
        "arr1": [rng.int(1, 100_000_000) for _ in range(N)],
        "arr2": [rng.int(1, 100_000_000) for _ in range(N)],
    }


def shared_start(rng):
    # Every number starts with 1234 and has eight digits, so long common prefixes are everywhere.
    return {
        "arr1": [rng.int(12_340_000, 12_349_999) for _ in range(N)],
        "arr2": [rng.int(12_340_000, 12_349_999) for _ in range(N)],
    }


def all_max(rng):
    # Every number is 10^8: the largest value, with nine digits, so the answer is the full length.
    return {"arr1": [100_000_000] * N, "arr2": [100_000_000] * N}


def mixed_lengths(rng):
    # Numbers of every length from one digit to eight, so prefixes of many sizes are in play.
    def number():
        digits = rng.int(1, 8)
        return rng.int(10 ** (digits - 1), 10 ** digits - 1)

    return {"arr1": [number() for _ in range(N)], "arr2": [number() for _ in range(N)]}
