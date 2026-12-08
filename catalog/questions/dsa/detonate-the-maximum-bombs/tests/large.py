"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_spread(rng):
    # Bombs anywhere on the plane, with radii up to the limit: most are isolated, a few chain together.
    return {"bombs": [[rng.int(1, 100_000), rng.int(1, 100_000), rng.int(1, 100_000)] for _ in range(N)]}


def random_dense(rng):
    # Bombs packed close together with small radii: many blasts reach many others.
    return {"bombs": [[rng.int(1, 1_000), rng.int(1, 1_000), rng.int(1, 50)] for _ in range(N)]}


def line_of_bombs(rng):
    # A hundred bombs in a row, each just reaching the next: one long chain.
    return {"bombs": [[i + 1, 1, 1] for i in range(N)]}
