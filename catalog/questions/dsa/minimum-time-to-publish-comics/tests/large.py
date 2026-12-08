# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_max(rng):
    printing = [rng.int(1, 10_000) for _ in range(10_000)]
    return {"comics": 100_000, "printing": printing, "binders": rng.int(1, 10_000), "minutes": rng.int(1, 10_000)}


def equal_max(rng):
    # Every printer equally fast at the limit, one binder: the bindings form one long queue.
    return {"comics": 100_000, "printing": [10_000] * 10_000, "binders": 1, "minutes": 10_000}


def single_printer_max(rng):
    # One fast printer feeding many binders at the limits.
    return {"comics": 100_000, "printing": [1], "binders": 10_000, "minutes": 10_000}
