"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30000


def depth_run(rng):
    # Position i sits at depth floor(log2(i + 1)), so every child is one more than its parent.
    return {"root": [(i + 1).bit_length() - 1 for i in range(N)]}


def small_values(rng):
    return {"root": [rng.int(-2, 2) for _ in range(N)]}


def limit_values(rng):
    return {"root": [30000 if rng.int(0, 1) == 0 else -30000 for _ in range(N)]}
