"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_lives(rng):
    # One hundred lives with random birth and death years across the whole span.
    logs = []
    for _ in range(100):
        birth = rng.int(1950, 2049)
        death = rng.int(birth + 1, 2050)
        logs.append([birth, death])
    return {"logs": logs}


def identical_crowd(rng):
    # One hundred copies of the same life, which is the most people any single year can hold.
    return {"logs": [[1984, 2031] for _ in range(100)]}


def short_decade(rng):
    # Short lives packed into a single decade, so many years tie for the top.
    logs = []
    for _ in range(rng.int(20, 100)):
        birth = rng.int(1950, 1959)
        logs.append([birth, birth + rng.int(1, 3)])
    return {"logs": logs}
