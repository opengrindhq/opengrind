"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_steps(rng):
    # IDs come from a small pool so they repeat. Removals only take away copies that are already there.
    count = [0] * 501
    nums = []
    freq = []
    for _ in range(100000):
        x = rng.int(1, 500)
        if count[x] > 0 and rng.int(0, 2) == 0:
            f = -rng.int(1, min(count[x], 100000))
        else:
            f = rng.int(1, 100000)
        count[x] += f
        nums.append(x)
        freq.append(f)
    return {"nums": nums, "freq": freq}


def same_id_grows(rng):
    # One ID gains a copy at every step, so the top count climbs all the way to the number of steps.
    return {"nums": [1] * 100000, "freq": [1] * 100000}


def spread_ids(rng):
    # Every ID appears once, in a shuffled order, each adding a random number of copies.
    ids = list(range(1, 100001))
    rng.shuffle(ids)
    return {"nums": ids, "freq": [rng.int(1, 100000) for _ in range(100000)]}
