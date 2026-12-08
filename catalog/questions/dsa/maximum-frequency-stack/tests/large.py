"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""


def random_ops(rng):
    calls = ["FreqStack"]
    inputs = [[]]
    size = 0
    for step in range(19_999):
        # Mostly pushes at first, so the stack grows large; then mostly pops, which then cost a lot each.
        push_chance = 9 if step < 12_000 else 3  # out of ten
        if size == 0 or rng.int(0, 9) < push_chance:
            calls.append("push")
            inputs.append([rng.int(0, 50)])
            size += 1
        else:
            calls.append("pop")
            inputs.append([])
            size -= 1
    return {"calls": calls, "inputs": inputs}


def drain_distinct(rng):
    values = [1_000_000_000, 0] + rng.sample(range(1, 1_000_000_000), 9_997)
    calls = ["FreqStack"] + ["push"] * len(values) + ["pop"] * len(values)
    inputs = [[]] + [[v] for v in values] + [[] for _ in values]
    return {"calls": calls, "inputs": inputs}
