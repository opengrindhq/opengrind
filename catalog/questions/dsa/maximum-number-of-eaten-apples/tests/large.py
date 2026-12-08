"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_batches(rng):
    # About a quarter of the days grow nothing; the other days grow random amounts that last random lengths.
    apples = []
    days = []
    for _ in range(N):
        if rng.int(0, 3) == 0:
            apples.append(0)
            days.append(0)
        else:
            apples.append(rng.int(1, 20_000))
            days.append(rng.int(1, 20_000))
    return {"apples": apples, "days": days}


def short_shelf(rng):
    # Every day grows apples that last only one to three days, so batches expire in the middle of a run.
    return {
        "apples": [rng.int(1, 20_000) for _ in range(N)],
        "days": [rng.int(1, 3) for _ in range(N)],
    }


def full_stock(rng):
    # Every day grows the largest amount, and the apples last the longest they can.
    return {"apples": [20_000] * N, "days": [20_000] * N}
