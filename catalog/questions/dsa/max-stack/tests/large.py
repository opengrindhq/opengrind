"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 10 ** 7


def random_ops(rng):
    calls = ["MaxStack"]
    inputs = [[]]
    size = 0
    names = ["pop", "top", "peek_max", "pop_max"]
    for _ in range(99999):
        r = rng.int(0, 9)
        if size == 0 or r < 4:
            calls.append("push")
            inputs.append([rng.int(-LIMIT, LIMIT)])
            size += 1
        else:
            name = names[(r - 4) % 4]
            if name in ("pop", "pop_max"):
                size -= 1
            calls.append(name)
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def monotone(rng):
    # Values climb from -10^7 to just under 10^7, then every popMax takes the newest maximum.
    calls = ["MaxStack"] + ["push"] * 50000 + ["pop_max"] * 50000
    inputs = [[]] + [[-LIMIT + 400 * i] for i in range(50000)] + [[]] * 50000
    return {"calls": calls, "inputs": inputs}


def limit_mix(rng):
    # Pushes alternate between the two limits; then a mix of calls that never empties the stack.
    calls = ["MaxStack"]
    inputs = [[]]
    for i in range(50000):
        calls.append("push")
        inputs.append([LIMIT if i % 2 == 0 else -LIMIT])
    size = 50000
    names = ["pop", "top", "peek_max", "pop_max"]
    for _ in range(50000):
        if size == 0 or rng.int(0, 3) == 0:
            calls.append("push")
            inputs.append([LIMIT if rng.int(0, 1) == 0 else -LIMIT])
            size += 1
            continue
        name = names[rng.int(0, 3)]
        if name in ("pop", "pop_max"):
            size -= 1
        calls.append(name)
        inputs.append([])
    return {"calls": calls, "inputs": inputs}
