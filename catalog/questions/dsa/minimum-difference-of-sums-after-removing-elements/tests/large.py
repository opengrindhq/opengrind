"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 66_666  # n for the large tests: 3 * N is 199,998 elements, under the 200,000 cap for generated inputs


def random_big(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(3 * N)]}


def two_blocks(rng):
    # The first 2n values are small and the last n are large, so the best cut sits near the end.
    return {"nums": [rng.int(1, 1_000) for _ in range(2 * N)] + [rng.int(90_000, 100_000) for _ in range(N)]}


def all_equal_big(rng):
    return {"nums": [100_000] * (3 * N)}
