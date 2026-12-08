"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence,
with the constructor first. Together change and find make at most 10^5 calls."""


def mixed_ops(rng):
    calls, inputs = ["NumberContainers"], [[]]
    for _ in range(100000):
        if rng.int(0, 2) == 0:
            calls.append("find")
            inputs.append([rng.int(1, 40)])
        else:
            calls.append("change")
            inputs.append([rng.int(1, 300), rng.int(1, 40)])
    return {"calls": calls, "inputs": inputs}


def one_number(rng):
    # 50,000 distinct indices all take the number 7, then 50,000 finds ask for it.
    indices = rng.sample(range(1, 10**9), 50000)
    calls = ["NumberContainers"] + ["change"] * 50000 + ["find"] * 50000
    inputs = [[]] + [[i, 7] for i in indices] + [[7]] * 50000
    return {"calls": calls, "inputs": inputs}


def limits(rng):
    # Indices and numbers near the top of the allowed range.
    calls, inputs = ["NumberContainers"], [[]]
    for _ in range(50000):
        calls.append("change")
        inputs.append([rng.int(10**9 - 2000, 10**9), rng.int(10**9 - 5, 10**9)])
    for _ in range(50000):
        calls.append("find")
        inputs.append([rng.int(10**9 - 5, 10**9)])
    return {"calls": calls, "inputs": inputs}
