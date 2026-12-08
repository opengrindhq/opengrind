"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mix(rng):
    # Twenty numbers from 0 to 45: the sum stays under 1000, as the statement requires.
    nums = [rng.int(0, 45) for _ in range(20)]
    # The target has the same parity as the sum, so some sign patterns can reach it.
    target = 2 * rng.int(-50, 50) + sum(nums) % 2
    return {"nums": nums, "target": target}


def fifty_each(rng):
    # Twenty 50s: the sum is exactly 1000, the largest the statement allows.
    return {"nums": [50] * 20, "target": 0}
