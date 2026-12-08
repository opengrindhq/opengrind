"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

SIZE = 100_000


def mixed_ops(rng):
    calls, inputs = ["Bitset"], [[SIZE]]
    names = ["fix", "unfix", "flip", "all", "one", "count"]
    for _ in range(99_000):
        name = names[rng.int(0, 5)]
        calls.append(name)
        inputs.append([rng.int(0, SIZE - 1)] if name in ("fix", "unfix") else [])
    calls.append("to_string")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def flip_heavy(rng):
    # Mostly flips and counts, with a few single-bit changes.
    calls, inputs = ["Bitset"], [[SIZE]]
    for _ in range(99_000):
        roll = rng.int(0, 9)
        if roll < 5:
            calls.append("flip")
            inputs.append([])
        elif roll < 7:
            calls.append("count")
            inputs.append([])
        elif roll == 7:
            calls.append("fix")
            inputs.append([rng.int(0, SIZE - 1)])
        else:
            calls.append("unfix")
            inputs.append([rng.int(0, SIZE - 1)])
    calls.append("to_string")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}


def edge_bits(rng):
    # Half the single-bit calls use the first or last bit, so the ends get hit again and again.
    calls, inputs = ["Bitset"], [[SIZE]]
    for _ in range(40_000):
        roll = rng.int(0, 5)
        if rng.int(0, 1):
            idx = 0 if rng.int(0, 1) == 0 else SIZE - 1
        else:
            idx = rng.int(0, SIZE - 1)
        if roll == 0:
            calls.append("fix"); inputs.append([idx])
        elif roll == 1:
            calls.append("unfix"); inputs.append([idx])
        elif roll == 2:
            calls.append("flip"); inputs.append([])
        elif roll == 3:
            calls.append("count"); inputs.append([])
        elif roll == 4:
            calls.append("one"); inputs.append([])
        else:
            calls.append("all"); inputs.append([])
    calls.append("to_string")
    inputs.append([])
    return {"calls": calls, "inputs": inputs}
