"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_large(rng):
    nums = [rng.int(1, 100_000) for _ in range(100_000)]
    return {"nums": nums, "k": rng.int(1, 100_000)}


def rising_mix_large(rng):
    rising = sorted(rng.sample(range(1, 100_001), 50_000))
    noise = [rng.int(1, 100_000) for _ in range(50_000)]
    return {"nums": rising + noise, "k": rng.int(1, 300)}


def narrow_values_large(rng):
    nums = [rng.int(1, 1_000) for _ in range(100_000)]
    return {"nums": nums, "k": 1}
