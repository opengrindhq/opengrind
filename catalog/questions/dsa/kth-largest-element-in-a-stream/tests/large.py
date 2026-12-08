"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _stream(k, nums, adds):
    return {"calls": ["KthLargest"] + ["add"] * len(adds), "inputs": [[k, nums]] + [[v] for v in adds]}


def k_at_limit(rng):
    k = 10000
    nums = [rng.int(-10000, 10000) for _ in range(k - 1)]
    adds = [rng.int(-10000, 10000) for _ in range(4800)]
    return _stream(k, nums, adds)


def rising_stream(rng):
    nums = rng.sample(range(-10000, 1), 7500)
    adds = sorted(rng.sample(range(1, 10001), 4000))
    return _stream(2500, nums, adds)


def heavy_repeats(rng):
    nums = [rng.int(-3, 3) for _ in range(9000)]
    adds = [rng.int(-1, 3) for _ in range(4000)]
    return _stream(4000, nums, adds)
