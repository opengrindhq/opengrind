"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_valid(rng):
    # A random start and end, with a step count that can reach them: the right length and parity.
    start = rng.int(1, 1000)
    end = rng.int(1, 1000)
    gap = abs(end - start)
    k = gap + 2 * rng.int(0, (1000 - gap) // 2)
    if k == 0:
        k = 2
    return {"start_pos": start, "end_pos": end, "k": k}


def random_any(rng):
    # Any start, end and step count within the limits. Most of these cannot be reached.
    return {"start_pos": rng.int(1, 1000), "end_pos": rng.int(1, 1000), "k": rng.int(1, 1000)}
