"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

EXTREMES = [-2147483648, 2147483647, 0]


def random_medium(rng):
    nums = [rng.int(0, 20) for _ in range(500)]
    calls, inputs = ["Solution"], [[nums]]
    for _ in range(300):
        calls.append("pick")
        inputs.append([nums[rng.int(0, 499)]])
    return {"calls": calls, "inputs": inputs}


def many_picks_same_value(rng):
    # Three matches for 4 at indices 0, 2 and 3. The 4,000 calls give a long run to measure the spread.
    nums = [4, 9, 4, 4, 2]
    return {"calls": ["Solution"] + ["pick"] * 4000, "inputs": [[nums]] + [[4]] * 4000}


def random_stream_big(rng):
    nums = [rng.int(0, 60) for _ in range(20000)]
    calls = ["Solution"] + ["pick"] * 10000
    inputs = [[nums]] + [[nums[rng.int(0, 19999)]] for _ in range(10000)]
    return {"calls": calls, "inputs": inputs}


def extreme_values_big(rng):
    nums = [EXTREMES[rng.int(0, 2)] for _ in range(20000)]
    calls = ["Solution"] + ["pick"] * 10000
    inputs = [[nums]] + [[nums[rng.int(0, 19999)]] for _ in range(10000)]
    return {"calls": calls, "inputs": inputs}


def single_value_big(rng):
    # Every position holds 3, so every call's answer can be any of 20,000 indices.
    return {"calls": ["Solution"] + ["pick"] * 10000, "inputs": [[[3] * 20000]] + [[3]] * 10000}
