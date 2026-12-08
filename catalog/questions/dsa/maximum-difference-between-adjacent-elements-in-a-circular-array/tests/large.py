"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# Length 100, the top of the range, with values across the whole allowed span.


def random_ring(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(100)]}


def ramp_ring(rng):
    # Values climb by 2, so every inner gap is small and the seam pair decides the answer.
    return {"nums": [-100 + 2 * i for i in range(100)]}


def alternating_ring(rng):
    # Every neighbour pair is 100 and -100, the largest possible gap.
    return {"nums": [100 if i % 2 == 0 else -100 for i in range(100)]}
