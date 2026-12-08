"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    nums = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N)}


def high_values(rng):
    # Every value has bit 29 set, so long runs appear and the length limit matters.
    nums = [rng.int(536_870_912, 1_000_000_000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1000, 50_000)}


def full_k(rng):
    # The window is the whole array, so every subarray counts.
    nums = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"nums": nums, "k": N}
