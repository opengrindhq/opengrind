"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def alternating_ring(rng):
    # Colors alternate all the way round, and the ring has an even length, so every tile is a group's middle.
    return {"colors": [i % 2 for i in range(N)]}


def random_ring(rng):
    return {"colors": [rng.int(0, 1) for _ in range(N)]}


def one_zero_ring(rng):
    # All blue except one red tile at a random place: exactly one group, whatever the position.
    colors = [1] * N
    colors[rng.int(0, N - 1)] = 0
    return {"colors": colors}
