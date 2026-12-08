"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _label(rng, low, high):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(low, high)))


def random_domains(rng):
    records = []
    for _ in range(N):
        parts = [_label(rng, 1, 4) for _ in range(rng.int(2, 3))]
        records.append(str(rng.int(1, 10_000)) + " " + ".".join(parts))
    return {"cpdomains": records}


def max_counts(rng):
    # Every count at the limit, and the names come from a small set so they repeat a lot.
    names = ["ab.cd", "cd.ab", "ab.ef.cd", "ef.cd"]
    return {"cpdomains": ["10000 " + names[rng.int(0, 3)] for _ in range(N)]}


def long_domains(rng):
    # Three long parts: about 98 characters per record, close to the limit of 100.
    records = []
    for _ in range(N):
        parts = [_label(rng, 28, 30) for _ in range(3)]
        records.append(str(rng.int(1000, 10_000)) + " " + ".".join(parts))
    return {"cpdomains": records}
