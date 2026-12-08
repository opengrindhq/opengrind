"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def mixed_ops(rng):
    calls = ["FrequencyTracker"]
    inputs = [[]]
    for _ in range(100000):
        r = rng.int(0, 9)
        if r < 5:
            calls.append("add")
            inputs.append([rng.int(1, 50)])
        elif r < 7:
            calls.append("delete_one")
            inputs.append([rng.int(1, 50)])
        else:
            calls.append("has_frequency")
            inputs.append([rng.int(1, 2000)])
    return {"calls": calls, "inputs": inputs}


def distinct_then_queries(rng):
    values = rng.sample(range(1, 100001), 50000)
    calls = ["FrequencyTracker"] + ["add"] * 50000 + ["has_frequency"] * 50000
    inputs = [[]] + [[v] for v in values] + [[rng.int(1, 3)] for _ in range(50000)]
    return {"calls": calls, "inputs": inputs}


def heavy_repeats(rng):
    calls = ["FrequencyTracker"] + ["add"] * 60000 + ["has_frequency"] * 40000
    inputs = [[]] + [[rng.int(99999, 100000)] for _ in range(60000)] + [[rng.int(1, 100000)] for _ in range(40000)]
    return {"calls": calls, "inputs": inputs}
