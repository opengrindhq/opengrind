# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_mix(rng):
    # 37 stacks sharing 1000 slots, 100,000 random calls: pushes about 60 percent of the time.
    n = 37
    s = 1000
    calls = ["NStacks"]
    inputs = [[n, s]]
    for _ in range(100000):
        if rng.int(1, 10) <= 6:
            calls.append("push")
            inputs.append([rng.int(1, 100000), rng.int(0, n - 1)])
        else:
            calls.append("pop")
            inputs.append([rng.int(0, n - 1)])
    return {"calls": calls, "inputs": inputs}


def full_load(rng):
    # 1000 stacks in 1000 slots. Each stack gets one maximum value first, so the array starts full.
    n = 1000
    s = 1000
    calls = ["NStacks"]
    inputs = [[n, s]]
    for m in range(n):
        calls.append("push")
        inputs.append([100000, m])
    for _ in range(99000):
        if rng.int(1, 3) == 1:
            calls.append("pop")
            inputs.append([rng.int(0, n - 1)])
        else:
            calls.append("push")
            inputs.append([rng.int(1, 100000), rng.int(0, n - 1)])
    return {"calls": calls, "inputs": inputs}


def single_busy(rng):
    # One stack using all 1000 slots, 100,000 random pushes and pops on it.
    n = 1
    s = 1000
    calls = ["NStacks"]
    inputs = [[n, s]]
    for _ in range(100000):
        if rng.int(1, 2) == 1:
            calls.append("push")
            inputs.append([rng.int(1, 100000), 0])
        else:
            calls.append("pop")
            inputs.append([0])
    return {"calls": calls, "inputs": inputs}


def one_per_stack(rng):
    # Every stack gets one value, then every stack is emptied, then one more push.
    n = 1000
    calls = ["NStacks"]
    inputs = [[n, n]]
    for m in range(n):
        calls.append("push")
        inputs.append([rng.int(1, 100000), m])
    for m in range(n):
        calls.append("pop")
        inputs.append([m])
    calls.append("push")
    inputs.append([rng.int(1, 100000), 0])
    return {"calls": calls, "inputs": inputs}
