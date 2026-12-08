"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
M = 20_000


def random_large(rng):
    bookings = []
    for _ in range(M):
        first = rng.int(1, N)
        bookings.append([first, rng.int(first, N), rng.int(1, 10_000)])
    return {"bookings": bookings, "n": N}


def full_large(rng):
    # Every booking covers the whole row at the largest seat count, so each flight ends at 200 million seats.
    return {"bookings": [[1, N, 10_000] for _ in range(M)], "n": N}


def skewed_large(rng):
    # Every booking starts at flight 1 and ends somewhere random: long ranges, and each flight is in many of them.
    return {"bookings": [[1, rng.int(1, N), rng.int(1, 10_000)] for _ in range(M)], "n": N}
