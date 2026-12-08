"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_fits(rng):
    # Group sizes spread over the whole range; elements are small, so most groups have a fit.
    return {
        "groups": [rng.int(1, 100_000) for _ in range(N)],
        "elements": [rng.int(1, 60) for _ in range(N)],
    }


def last_fit(rng):
    # Every group is 100,000 and only the last element fits it, so each scan runs to the end.
    return {"groups": [100_000] * N, "elements": [3] * (N - 1) + [4]}


def even_only(rng):
    # Every element is even, so odd groups get -1 and even groups find a fit somewhere in the list.
    return {
        "groups": [rng.int(1, 100_000) for _ in range(N)],
        "elements": [2 * rng.int(1, 50_000) for _ in range(N)],
    }
