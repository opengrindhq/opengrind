"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 100_000


def random_values(rng):
    return {"nums": [rng.int(2, LIMIT) for _ in range(N)]}


def planted_chains(rng):
    # Random values with a few square chains hidden at random positions.
    nums = [rng.int(2, LIMIT) for _ in range(N)]
    chains = [[2, 4, 16, 256, 65536], [3, 9, 81], [5, 25, 625], [7, 49, 2401]]
    values = [v for chain in chains for v in chain]
    spots = rng.sample(range(N), len(values))
    for spot, v in zip(spots, values):
        nums[spot] = v
    return {"nums": nums}


def all_twos(rng):
    # One distinct value only, repeated: no two values form a streak.
    return {"nums": [2] * N}
