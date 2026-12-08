"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000
MAX = 10**9


def random_pair(rng):
    arr1 = [rng.int(0, MAX) for _ in range(N)]
    arr2 = [rng.int(0, MAX) for _ in range(N)]
    # Both limits appear in arr1, so the widest values are in play.
    arr1[0] = 0
    arr1[-1] = MAX
    return {"arr1": arr1, "arr2": arr2}


def decreasing_big(rng):
    # arr1 falls from the limit down, and arr2 climbs in steps of 500,000 up to the limit.
    return {
        "arr1": [MAX - i for i in range(N)],
        "arr2": [i * 500000 for i in range(1, N + 1)],
    }


def triples(rng):
    # Each value is repeated three times in a row, and arr2 is random.
    return {
        "arr1": [i // 3 for i in range(N)],
        "arr2": [rng.int(0, MAX) for _ in range(N)],
    }
