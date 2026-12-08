"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_bags(rng):
    # Capacities and current loads across the whole allowed range, with a large spare pile.
    capacity = [rng.int(1, 10 ** 9) for _ in range(N)]
    rocks = [rng.int(0, c) for c in capacity]
    return {"capacity": capacity, "rocks": rocks, "additional_rocks": rng.int(1, 10 ** 9)}


def small_gaps(rng):
    # Small capacities, half the bags empty and half half-full, so most bags can be filled.
    capacity = [rng.int(1, 10) for _ in range(N)]
    rocks = [rng.int(0, 1) * c // 2 for c in capacity]
    return {"capacity": capacity, "rocks": rocks, "additional_rocks": rng.int(1, 10 ** 9)}


def ramp_capacity(rng):
    # Capacities climb steadily and every bag starts empty, so the spare pile runs out part way up.
    capacity = [i + 1 for i in range(N)]
    rocks = [0] * N
    return {"capacity": capacity, "rocks": rocks, "additional_rocks": rng.int(1, 10 ** 9)}
