"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _run(rng, values):
    # A random run of 1000 valid calls: next and peek only while a value is left.
    calls, inputs = ["PeekingIterator"], [[values]]
    pos = 0
    for _ in range(1000):
        choice = rng.int(0, 2) if pos < len(values) else 0
        if choice == 0:
            calls.append("has_next")
        elif choice == 1:
            calls.append("peek")
        else:
            calls.append("next")
            pos += 1
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def random_run(rng):
    return _run(rng, [rng.int(1, 1000) for _ in range(N)])


def all_equal_run(rng):
    return _run(rng, [rng.int(1, 1000)] * N)


def limits_run(rng):
    return _run(rng, [1000] + [rng.int(1, 1000) for _ in range(N - 2)] + [1])
