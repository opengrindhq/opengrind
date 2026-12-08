"""Generators for the large tests. Each takes the harness's seeded rng and returns the call sequence.
Expected outputs are computed by the build, never written here."""

# Adds are the most common call, so the queue fills and the full case is exercised often.
NAMES = ["en_queue"] * 5 + ["de_queue"] * 2 + ["front", "rear", "is_full"]


def _ops(rng, k, count):
    calls = ["MyCircularQueue"]
    inputs = [[k]]
    for _ in range(count):
        name = NAMES[rng.int(0, 9)]
        calls.append(name)
        inputs.append([rng.int(0, 1000)] if name == "en_queue" else [])
    return {"calls": calls, "inputs": inputs}


def random_full(rng):
    return _ops(rng, 1000, 3000)


def random_small(rng):
    return _ops(rng, 3, 3000)
