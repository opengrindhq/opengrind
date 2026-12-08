"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

# Every x already used by an example or an explicit test. The random test draws from the rest.
USED = {1, 2, 10, 11, 12, 14, 19, 20, 27, 37, 45, 50, 81, 90, 99, 100}


def random_unused(rng):
    pool = [value for value in range(1, 101) if value not in USED]
    return {"x": rng.sample(pool, 1)[0]}
