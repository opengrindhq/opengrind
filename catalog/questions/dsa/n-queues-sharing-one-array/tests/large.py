"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ops(rng):
    n = 50_000
    s = 100_000
    calls = ["NQueues"]
    inputs = [[n, s]]
    for _ in range(100_000):
        if rng.int(0, 2) == 0:
            calls.append("dequeue")
            inputs.append([rng.int(0, n - 1)])
        else:
            calls.append("enqueue")
            inputs.append([rng.int(1, 1_000_000_000), rng.int(0, n - 1)])
    return {"calls": calls, "inputs": inputs}


def single_fill(rng):
    # One queue takes 70,000 values, filling most of the array, then 30,000 dequeues drain part of it.
    s = 100_000
    calls = ["NQueues"]
    inputs = [[1, s]]
    for _ in range(70_000):
        calls.append("enqueue")
        inputs.append([rng.int(1, 1_000_000_000), 0])
    for _ in range(30_000):
        calls.append("dequeue")
        inputs.append([0])
    return {"calls": calls, "inputs": inputs}


def spread_queues(rng):
    n = 100_000
    s = 100_000
    calls = ["NQueues"]
    inputs = [[n, s]]
    for _ in range(60_000):
        calls.append("enqueue")
        inputs.append([rng.int(1, 1_000_000_000), rng.int(0, n - 1)])
    for _ in range(40_000):
        calls.append("dequeue")
        inputs.append([rng.int(0, n - 1)])
    return {"calls": calls, "inputs": inputs}
