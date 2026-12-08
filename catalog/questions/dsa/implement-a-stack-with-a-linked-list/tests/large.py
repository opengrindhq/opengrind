"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def push_then_drain(rng):
    # Fifty thousand pushes of large values, then the first 49,999 pops.
    names = ["push"] * 50_000 + ["pop"] * 49_999
    inputs = [[rng.int(0, LIMIT)] for _ in range(50_000)] + [[] for _ in range(49_999)]
    return {"calls": ["LinkedStack"] + names, "inputs": [[]] + inputs}


def random_operations(rng):
    # About a hundred thousand calls, mixing every operation at random.
    names, inputs = [], []
    for _ in range(99_999):
        r = rng.int(0, 9)
        if r < 4:
            names.append("push")
            inputs.append([rng.int(0, LIMIT)])
        elif r < 6:
            names.append("pop")
            inputs.append([])
        elif r < 7:
            names.append("top")
            inputs.append([])
        elif r < 8:
            names.append("size")
            inputs.append([])
        else:
            names.append("is_empty")
            inputs.append([])
    return {"calls": ["LinkedStack"] + names, "inputs": [[]] + inputs}
