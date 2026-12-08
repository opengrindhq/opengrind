"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_ops(rng):
    calls = ["OrderedQueue"]
    inputs = [[]]
    for _ in range(N - 1):
        pick = rng.int(0, 2)
        if pick == 0:
            calls.append("enqueue")
            inputs.append([rng.int(0, 1000)])
        elif pick == 1:
            calls.append("dequeue")
            inputs.append([])
        else:
            calls.append("contains")
            inputs.append([rng.int(0, 1000)])
    return {"calls": calls, "inputs": inputs}


def full_drain(rng):
    # Distinct values up to the limit, all added, then all removed.
    vals = list(range(1, 50_000))
    rng.shuffle(vals)
    values = [v * 20_000 for v in vals]
    values[0] = 1_000_000_000
    calls = ["OrderedQueue"]
    inputs = [[]]
    for v in values:
        calls.append("enqueue")
        inputs.append([v])
    for _ in range(len(values)):
        calls.append("dequeue")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def many_lookups(rng):
    # Fill the queue, then mostly look values up.
    vals = list(range(1, 50_000))
    rng.shuffle(vals)
    calls = ["OrderedQueue"]
    inputs = [[]]
    for v in vals:
        calls.append("enqueue")
        inputs.append([v])
    for _ in range(N - 1 - len(vals)):
        calls.append("contains")
        inputs.append([rng.int(1, 100_000)])
    return {"calls": calls, "inputs": inputs}
