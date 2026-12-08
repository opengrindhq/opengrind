"""Generators for the large tests. Each takes the harness's seeded rng and returns the call sequence.
Expected outputs are computed by the build, never written here."""

OPS = ["add", "remove", "contains"]


def _mixed(rng, low, high):
    # 10,000 operations, the most the statement allows, with keys drawn from low to high.
    calls = ["MyHashSet"]
    inputs = [[]]
    for _ in range(10000):
        calls.append(OPS[rng.int(0, 2)])
        inputs.append([rng.int(low, high)])
    return {"calls": calls, "inputs": inputs}


def random_wide(rng):
    return _mixed(rng, 0, 1000000)


def random_narrow(rng):
    return _mixed(rng, 0, 40)


def distinct_keys(rng):
    keys = rng.sample(range(0, 1000001), 6000)
    probes = [rng.int(0, 1000000) for _ in range(4000)]
    calls = ["MyHashSet"] + ["add"] * 6000 + ["contains"] * 4000
    inputs = [[]] + [[k] for k in keys] + [[p] for p in probes]
    return {"calls": calls, "inputs": inputs}
