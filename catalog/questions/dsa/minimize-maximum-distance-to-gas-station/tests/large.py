"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_gaps(rng):
    positions = [0]
    for _ in range(4999):
        positions.append(positions[-1] + rng.int(1, 200000))
    return {"positions": positions, "k": rng.int(50000, 100000)}


def random_gaps_few(rng):
    positions = [0]
    for _ in range(4999):
        positions.append(positions[-1] + rng.int(1, 200000))
    return {"positions": positions, "k": rng.int(1, 20)}


def random_wide(rng):
    # Mostly short gaps, with an occasional long one.
    positions = [0]
    for i in range(4999):
        if i % 1000 == 999:
            step = rng.int(100000, 200000)
        else:
            step = rng.int(1, 100)
        positions.append(positions[-1] + step)
    return {"positions": positions, "k": rng.int(1, 100000)}
