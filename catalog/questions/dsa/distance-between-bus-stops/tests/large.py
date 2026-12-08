"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_ring(rng):
    return {
        "distance": [rng.int(0, 10_000) for _ in range(N)],
        "start": rng.int(0, N - 1),
        "destination": rng.int(0, N - 1),
    }


def full_ring(rng):
    # Every road at the limit: both ways are equal, so the answer is half the total.
    return {"distance": [10_000] * N, "start": 0, "destination": 5_000}


def reverse_ring(rng):
    # The destination comes before the start, so the route has to be read the other way round.
    return {"distance": [rng.int(0, 10_000) for _ in range(N)], "start": N - 1, "destination": 1}
