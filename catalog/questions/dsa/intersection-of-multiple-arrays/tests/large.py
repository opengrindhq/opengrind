"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def shared_core(rng):
    # Ten lists of 100 values each (1000 in all). Twenty values sit in every list; the rest are random.
    pool = list(range(1, 1001))
    core = rng.sample(pool, 20)
    rest = [v for v in pool if v not in core]
    lists = []
    for _ in range(10):
        values = core + rng.sample(rest, 80)
        rng.shuffle(values)
        lists.append(values)
    return {"nums": lists}


def full_list(rng):
    # One list holding every value from 1 to 1000, in random order.
    values = list(range(1, 1001))
    rng.shuffle(values)
    return {"nums": [values]}


def singleton_storm(rng):
    # 1000 lists of one random value each: almost surely no value is in all of them.
    return {"nums": [[rng.int(1, 1000)] for _ in range(1000)]}
