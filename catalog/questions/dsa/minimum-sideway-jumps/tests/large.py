"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 500_000  # the road length n; the obstacles list has n + 1 entries


def small_road(rng):
    return {"obstacles": [0] + [rng.int(0, 3) for _ in range(11)] + [0]}


def random_road(rng):
    # Every point gets a random obstacle or none, so the frog is forced to jump often.
    return {"obstacles": [0] + [rng.int(0, 3) for _ in range(N - 1)] + [0]}


def cycling_lanes(rng):
    # The obstacle lane moves on every point, so the frog must change lanes at almost every step.
    return {"obstacles": [0] + [(i % 3) + 1 for i in range(1, N)] + [0]}


def sparse_road(rng):
    # Most points are clear, with an obstacle in about one point in ten.
    return {"obstacles": [0] + [rng.int(1, 3) if rng.int(0, 9) == 0 else 0 for _ in range(N - 1)] + [0]}
