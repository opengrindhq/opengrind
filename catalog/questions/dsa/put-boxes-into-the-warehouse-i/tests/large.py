"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_case(rng):
    boxes = [rng.int(1, 1_000_000_000) for _ in range(N)]
    warehouse = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"boxes": boxes, "warehouse": warehouse}


def rising_rooms(rng):
    # Rooms get taller with depth, so the first room sets the limit for every room behind it.
    warehouse = [(i + 1) * 10_000 for i in range(N)]
    boxes = [rng.int(1, 10_000) for _ in range(N)]
    return {"boxes": boxes, "warehouse": warehouse}


def equal_max(rng):
    # Every box and every room at the limit: the largest possible answer.
    return {"boxes": [10**9] * N, "warehouse": [10**9] * N}
