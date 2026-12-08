"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_session(rng):
    # A long random mix of calls. Pops, tops and reads only happen when the stack has something in it.
    calls, inputs, size = ["MinStack"], [[]], 0
    for _ in range(29990):
        r = rng.int(0, 9)
        if size == 0 or r < 5:
            calls.append("push")
            inputs.append([rng.int(-2147483648, 2147483647)])
            size += 1
        elif r < 7:
            calls.append("pop")
            inputs.append([])
            size -= 1
        elif r < 8:
            calls.append("top")
            inputs.append([])
        else:
            calls.append("get_min")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def push_then_drain(rng):
    # Many values in, then a read of the minimum and a pop, again and again until the stack is empty.
    n = 9999
    calls, inputs = ["MinStack"], [[]]
    for _ in range(n):
        calls.append("push")
        inputs.append([rng.int(-10000, 10000)])
    for _ in range(n):
        calls.append("get_min")
        inputs.append([])
        calls.append("pop")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
