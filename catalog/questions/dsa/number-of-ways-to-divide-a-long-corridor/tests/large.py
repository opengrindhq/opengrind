"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_corridor(rng):
    # Every cell is a seat or a plant at random.
    return {"corridor": "".join("S" if rng.int(0, 1) else "P" for _ in range(N))}


def pair_blocks(rng):
    # Seat pairs separated by runs of 0 to 3 plants, cut to the full length.
    parts, total = [], 0
    while total < N:
        block = "SS" + "P" * rng.int(0, 3)
        parts.append(block)
        total += len(block)
    return {"corridor": "".join(parts)[:N]}


def long_gap(rng):
    # Two pairs of seats with one long run of plants between them.
    return {"corridor": "SS" + "P" * (N - 4) + "SS"}
