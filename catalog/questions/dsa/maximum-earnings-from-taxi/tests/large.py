"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
M = 30_000


def random_rides(rng):
    rides = []
    for _ in range(M):
        start = rng.int(1, N - 1)
        end = rng.int(start + 1, N)
        rides.append([start, end, rng.int(1, 100_000)])
    return {"n": N, "rides": rides}


def chain_rides(rng):
    # Back-to-back one-point rides, each with the largest tip: the total runs past 32 bits.
    return {"n": N, "rides": [[i, i + 1, 100_000] for i in range(1, M + 1)]}


def nested_rides(rng):
    # Every ride starts at the left end and stops nearer the right, so the trips are nested.
    return {"n": N, "rides": [[i, N + 1 - i, rng.int(1, 100_000)] for i in range(1, M + 1)]}
