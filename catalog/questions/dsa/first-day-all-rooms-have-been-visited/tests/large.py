"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_visits(rng):
    return {"next_visit": [rng.int(0, i) for i in range(N)]}


def all_back_to_zero(rng):
    return {"next_visit": [0] * N}


def each_room_self(rng):
    return {"next_visit": list(range(N))}
