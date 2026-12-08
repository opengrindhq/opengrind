"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

OPS = 50000  # the limit on add_num and find_median calls together


def _stream(rng, add_percent, value):
    # The first call is always an add, so every find_median comes after at least one number.
    calls, inputs = ["MedianFinder"], [[]]
    for i in range(OPS):
        if i == 0 or rng.int(1, 100) <= add_percent:
            calls.append("add_num")
            inputs.append([value(i)])
        else:
            calls.append("find_median")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def random_stream(rng):
    return _stream(rng, 50, lambda i: rng.int(-100000, 100000))


def extremes_stream(rng):
    return _stream(rng, 60, lambda i: rng.int(0, 1) * 200000 - 100000)


def rising_stream(rng):
    # Every number is a new largest, so the median keeps moving up the stream.
    return _stream(rng, 50, lambda i: -100000 + i * 3)
