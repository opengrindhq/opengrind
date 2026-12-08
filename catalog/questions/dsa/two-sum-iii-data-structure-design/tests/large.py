"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_mix(rng):
    ops = ["add"] * 9000 + ["find"] * 1000
    rng.shuffle(ops)
    inputs = [[]]
    for op in ops:
        if op == "add":
            inputs.append([rng.int(-100000, 100000)])
        else:
            inputs.append([rng.int(-200000, 200000)])
    return {"calls": ["TwoSum"] + ops, "inputs": inputs}


def all_equal_stream(rng):
    # Nine thousand copies of 7: find(14) is true at once, find(15) has to look at every pair.
    finds = [[14 if i % 2 == 0 else 15] for i in range(1000)]
    return {"calls": ["TwoSum"] + ["add"] * 9000 + ["find"] * 1000,
            "inputs": [[]] + [[7]] * 9000 + finds}
