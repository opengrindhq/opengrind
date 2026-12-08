"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

OPS = 100_000  # the limit on calls to add and count together


def big_random(rng):
    # Wide random intervals that overlap heavily, with a count every hundred calls.
    calls, inputs = ["CountIntervals"], [[]]
    for i in range(OPS):
        if i % 100 == 99:
            calls.append("count")
            inputs.append([])
        else:
            left = rng.int(1, 1_000_000_000)
            right = min(1_000_000_000, left + rng.int(0, 2_000_000))
            calls.append("add")
            inputs.append([left, right])
    return {"calls": calls, "inputs": inputs}


def big_disjoint(rng):
    # Intervals that never touch, arriving in random order, so each one lands in the middle of what is stored.
    slots = list(range(99_000))
    rng.shuffle(slots)
    calls, inputs = ["CountIntervals"], [[]]
    for n, slot in enumerate(slots, 1):
        left = slot * 10_000 + 1
        calls.append("add")
        inputs.append([left, left + rng.int(0, 9_000)])
        if n % 99 == 0:
            calls.append("count")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}
