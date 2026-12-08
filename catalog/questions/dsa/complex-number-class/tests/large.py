"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def plus_row(rng):
    calls = ["ComplexNumber"] + ["plus"] * 99998 + ["print"]
    inputs = [[rng.int(-10000, 10000), rng.int(-10000, 10000)]]
    inputs += [[rng.int(-10000, 10000), rng.int(-10000, 10000)] for _ in range(99998)]
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def plus_limit_run(rng):
    # Every part at the limit: the constructor and 99,998 adds of 10000 each, a sum of 99,999 × 10000 = 999,990,000.
    calls = ["ComplexNumber"] + ["plus"] * 99998 + ["print"]
    inputs = [[10000, 10000]] + [[10000, 10000] for _ in range(99998)] + [[]]
    return {"calls": calls, "inputs": inputs}


def multiply_pair(rng):
    a = rng.int(-9999, 9999)
    b = rng.int(-9999, 9999)
    return {"calls": ["ComplexNumber", "multiply", "print"], "inputs": [[a, b], [10000, -10000], []]}
