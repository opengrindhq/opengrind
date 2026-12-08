"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _mixed(rng, count):
    # Only pops and peeks while the queue holds a value, so every call is valid.
    calls, inputs = ["MyQueue"], [[]]
    size = 0
    for _ in range(count):
        roll = rng.int(0, 9)
        if size == 0 or roll < 4:
            calls.append("push")
            inputs.append([rng.int(1, 9)])
            size += 1
        elif roll < 7:
            calls.append("pop")
            inputs.append([])
            size -= 1
        elif roll < 9:
            calls.append("peek")
            inputs.append([])
        else:
            calls.append("empty")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def max_calls_mix(rng):
    return _mixed(rng, 100)


def short_mix(rng):
    return _mixed(rng, 30)


def value_limits_drain(rng):
    # Fifty pushes of the smallest and largest values, then all fifty drained.
    calls = ["MyQueue"] + ["push"] * 50 + ["pop"] * 50
    inputs = [[]] + [[9 if i % 2 else 1] for i in range(50)] + [[] for _ in range(50)]
    return {"calls": calls, "inputs": inputs}
