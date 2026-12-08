"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the calls and their inputs.
Expected outputs are computed by the build, never written here."""


def mixed_ops(rng):
    # A random mix of pushes, increments and pops, with each method called at most 1000 times.
    calls, inputs = ["CustomStack"], [[1000]]
    counts = {"push": 0, "increment": 0, "pop": 0}
    for _ in range(3000):
        r = rng.int(0, 2)
        if r == 0 and counts["push"] < 1000:
            calls.append("push")
            inputs.append([rng.int(1, 1000)])
            counts["push"] += 1
        elif r == 1 and counts["increment"] < 1000:
            calls.append("increment")
            inputs.append([rng.int(1, 1000), rng.int(0, 100)])
            counts["increment"] += 1
        elif counts["pop"] < 1000:
            calls.append("pop")
            inputs.append([])
            counts["pop"] += 1
    return {"calls": calls, "inputs": inputs}


def heavy_increments(rng):
    # 1000 pushes fill the stack, then 1000 increments, then 1000 pops.
    calls = ["CustomStack"] + ["push"] * 1000 + ["increment"] * 1000 + ["pop"] * 1000
    inputs = [[1000]]
    inputs += [[rng.int(1, 1000)] for _ in range(1000)]
    inputs += [[rng.int(1, 1000), rng.int(0, 100)] for _ in range(1000)]
    inputs += [[] for _ in range(1000)]
    return {"calls": calls, "inputs": inputs}


def tiny_cap(rng):
    # A stack that holds one item, driven by push, increment and pop in turn.
    calls, inputs = ["CustomStack"], [[1]]
    for _ in range(333):
        calls += ["push", "increment", "pop"]
        inputs += [[rng.int(1, 1000)], [rng.int(1, 1000), rng.int(0, 100)], []]
    return {"calls": calls, "inputs": inputs}
