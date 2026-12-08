"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
HEIGHTS = list(range(1, 100001))


def _name(rng):
    return "".join(chr(rng.int(97, 122)) for _ in range(rng.int(1, 20)))


def random_people(rng):
    names = [_name(rng) for _ in range(N)]
    return {"names": names, "heights": rng.sample(HEIGHTS, N)}


def rising_people(rng):
    names = [_name(rng) for _ in range(N)]
    heights = [i * 100 + 1 for i in range(N)]
    return {"names": names, "heights": heights}


def repeated_names(rng):
    pool = [_name(rng) for _ in range(3)]
    names = [pool[rng.int(0, 2)] for _ in range(N)]
    return {"names": names, "heights": rng.sample(HEIGHTS, N)}
