"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_VALUE = 1_000_000_000


def random_mix(rng):
    # Distinct positions in random order, random healths, and a random direction for each robot.
    positions = rng.sample(range(1, MAX_VALUE + 1), N)
    healths = [rng.int(1, MAX_VALUE) for _ in range(N)]
    directions = "".join("L" if rng.int(0, 1) else "R" for _ in range(N))
    return {"positions": positions, "healths": healths, "directions": directions}


def all_right(rng):
    # Every robot moves right, so nobody collides.
    positions = rng.sample(range(1, MAX_VALUE + 1), N)
    healths = [rng.int(1, 1000) for _ in range(N)]
    return {"positions": positions, "healths": healths, "directions": "R" * N}


def alternating(rng):
    # Positions in order, right-mover then left-mover in turn, and equal healths: each pair cancels out.
    positions = sorted(rng.sample(range(1, MAX_VALUE + 1), N))
    healths = [7] * N
    return {"positions": positions, "healths": healths, "directions": "RL" * (N // 2)}
