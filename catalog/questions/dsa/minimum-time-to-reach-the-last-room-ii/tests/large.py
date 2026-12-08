"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 750


def random_grid(rng):
    # Opening seconds spread over the whole range, up to the limit of 10^9.
    return {"move_time": [[rng.int(0, 1000000000) for _ in range(SIZE)] for _ in range(SIZE)]}


def zero_grid(rng):
    # Every room is open at once, so only the alternating step costs matter.
    return {"move_time": [[0] * SIZE for _ in range(SIZE)]}


def striped_grid(rng):
    # A repeating pattern of opening seconds with large jumps between neighbouring rooms.
    return {"move_time": [[(row * 7919 + col * 104729) % 1000000000 for col in range(SIZE)] for row in range(SIZE)]}
