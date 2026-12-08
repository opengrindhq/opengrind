# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def _register(rng, n, cap_lo, cap_hi):
    calls = ["RoutingRegistry"]
    inputs = [[]]
    order = list(range(n))
    rng.shuffle(order)
    for i in order:
        calls.append("add_region")
        inputs.append(["dc" + str(i), rng.int(-8500, 8500) / 100, rng.int(-17900, 17900) / 100, rng.int(cap_lo, cap_hi)])
    return calls, inputs, ["dc" + str(i) for i in range(n)]


def _mix(rng, calls, inputs, names, count):
    for _ in range(count):
        if rng.int(0, 9) == 0:
            calls.append("set_health")
            inputs.append([names[rng.int(0, len(names) - 1)], rng.int(0, 1) == 1])
        else:
            calls.append("nearest")
            inputs.append([rng.int(-9000, 9000) / 100, rng.int(-18000, 18000) / 100])
    return {"calls": calls, "inputs": inputs}


def random_registry(rng):
    calls, inputs, names = _register(rng, 300, 0, 1000)
    return _mix(rng, calls, inputs, names, 1000)


def all_down_registry(rng):
    calls, inputs, names = _register(rng, 300, 1, 1000)
    for name in names:
        calls.append("set_health")
        inputs.append([name, False])
    for _ in range(700):
        calls.append("nearest")
        inputs.append([rng.int(-9000, 9000) / 100, rng.int(-18000, 18000) / 100])
    return {"calls": calls, "inputs": inputs}


def full_capacity_registry(rng):
    calls, inputs, names = _register(rng, 300, 1000000, 1000000)
    return _mix(rng, calls, inputs, names, 1000)
