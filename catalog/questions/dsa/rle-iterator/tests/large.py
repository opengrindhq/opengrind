"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _calls(encoding, ns):
    return {"calls": ["RLEIterator"] + ["next"] * len(ns), "inputs": [[encoding]] + [[n] for n in ns]}


def long_runs(rng):
    encoding = []
    for _ in range(500):
        encoding.append(rng.int(999999000, 1000000000))
        encoding.append(rng.int(0, 1000000000))
    ns = [rng.int(900000000, 1000000000) for _ in range(1000)]
    return _calls(encoding, ns)


def random_runs(rng):
    encoding = []
    for _ in range(500):
        encoding.append(rng.int(0, 1000000000))
        encoding.append(rng.int(0, 1000000000))
    ns = [rng.int(1, 1000000000) for _ in range(1000)]
    return _calls(encoding, ns)


def small_runs(rng):
    encoding = []
    for _ in range(500):
        encoding.append(rng.int(0, 4))
        encoding.append(rng.int(0, 1000000000))
    ns = [rng.int(1, 6) for _ in range(1000)]
    return _calls(encoding, ns)
