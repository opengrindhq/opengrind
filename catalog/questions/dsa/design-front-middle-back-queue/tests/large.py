"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PUSHES = ["push_front", "push_middle", "push_back"]
POPS = ["pop_front", "pop_middle", "pop_back"]
CALLS = 1000


def _calls(names, rng, big=True):
    # One constructor call, then CALLS method calls; each push carries a value of 1 to 10^9.
    calls = ["FrontMiddleBackQueue"]
    inputs = [[]]
    for _ in range(CALLS):
        name = names[rng.int(0, len(names) - 1)]
        calls.append(name)
        inputs.append([rng.int(1, 1000000000)] if name.startswith("push") else [])
    return {"calls": calls, "inputs": inputs}


def random_mix(rng):
    return _calls(PUSHES + POPS, rng)


def push_heavy(rng):
    # Pushes outnumber pops, so the queue grows to hundreds of items before any shrinking.
    names = PUSHES + PUSHES + POPS[:1]
    return _calls(names, rng)


def middle_heavy(rng):
    # Mostly middle operations, which is where the even and odd counts differ.
    return _calls(["push_middle", "pop_middle", "push_middle", "pop_middle", "push_back", "pop_front"], rng)
