"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000_000


def anchored_walk(rng):
    # The original wanders by small steps, and every bound is built around one shared copy, so some copies fit.
    original = [500_000_000]
    for _ in range(N - 1):
        step = rng.int(-3, 3)
        original.append(min(TOP, max(1, original[-1] + step)))
    anchor = 500_000_000
    bounds = []
    for value in original:
        copy_value = anchor + (value - original[0])
        bounds.append([copy_value - rng.int(0, 5), copy_value + rng.int(0, 5)])
    return {"original": original, "bounds": bounds}


def full_range(rng):
    # Every entry is 1 and may be any value up to the limit, so the count is as large as it gets.
    return {"original": [1] * N, "bounds": [[1, TOP] for _ in range(N)]}


def shifted_blocks(rng):
    # Each step is 1, and each pair is 5 wide and moves along with the original.
    return {"original": [i + 1 for i in range(N)], "bounds": [[i + 5, i + 10] for i in range(N)]}
