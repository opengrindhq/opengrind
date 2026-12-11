"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LIMIT = 1000000


def all_highest(rng):
    nums = [LIMIT] * 1000
    return {"calls": ["ArrayWrapper", "add", "to_string"], "inputs": [[nums], [list(nums)], []]}


def all_lowest(rng):
    nums = [-LIMIT] * 1000
    return {"calls": ["ArrayWrapper", "to_string", "add"], "inputs": [[nums], [], [list(nums)]]}


def many_calls(rng):
    nums = [rng.int(-LIMIT, LIMIT) for _ in range(1000)]
    calls, inputs = ["ArrayWrapper"], [[nums]]
    for i in range(999):
        if i % 10 == 9:
            calls.append("to_string")
            inputs.append([])
        else:
            calls.append("add")
            inputs.append([[rng.int(-LIMIT, LIMIT) for _ in range(rng.int(0, 1000))]])
    return {"calls": calls, "inputs": inputs}
