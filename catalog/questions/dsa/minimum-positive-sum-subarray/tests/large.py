"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_random(rng):
    nums = [rng.int(-1000, 1000) for _ in range(100)]
    return {"nums": nums, "l": rng.int(1, 30), "r": rng.int(50, 100)}


def big_all_max(rng):
    # Every value at the top of the range: the answer is the single largest value.
    return {"nums": [1000] * 100, "l": 1, "r": 100}


def big_no_answer(rng):
    # Every value at the bottom of the range: no window can sum above 0.
    return {"nums": [-1000] * 100, "l": 1, "r": 100}
