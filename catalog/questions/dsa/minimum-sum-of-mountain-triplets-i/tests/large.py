"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def large_random(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)]}


def large_rise_fall(rng):
    # Climbs from 1 to 25, then falls from 50 to 26: the peak 25 has nothing smaller on its right, so the best peak is 27, with sum 1 + 27 + 26.
    return {"nums": [i + 1 for i in range(25)] + [50 - i for i in range(25)]}


def large_zigzag(rng):
    # Alternating 1 and 50: many peak triples, all with the same small sum.
    return {"nums": [50 if i % 2 else 1 for i in range(N)]}
