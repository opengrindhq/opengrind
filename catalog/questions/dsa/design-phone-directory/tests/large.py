"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _mixed(rng, max_numbers, ops):
    # A random mix of get (40%), check (30%) and release (30%) on numbers from 0 to max_numbers - 1.
    calls = ["PhoneDirectory"]
    inputs = [[max_numbers]]
    for _ in range(ops):
        r = rng.int(0, 9)
        if r < 4:
            calls.append("get")
            inputs.append([])
        elif r < 7:
            calls.append("check")
            inputs.append([rng.int(0, max_numbers - 1)])
        else:
            calls.append("release")
            inputs.append([rng.int(0, max_numbers - 1)])
    return {"calls": calls, "inputs": inputs}


def random_small(rng):
    return _mixed(rng, 30, 200)


def random_full(rng):
    return _mixed(rng, 10000, 20000)


def fill_and_recycle(rng):
    # Take every one of 5000 numbers, release 5000 numbers at random, then take all of them again.
    calls = ["PhoneDirectory"] + ["get"] * 5000
    inputs = [[5000]] + [[] for _ in range(5000)]
    for _ in range(5000):
        calls.append("release")
        inputs.append([rng.int(0, 4999)])
    calls += ["get"] * 5000
    inputs += [[] for _ in range(5000)]
    return {"calls": calls, "inputs": inputs}
