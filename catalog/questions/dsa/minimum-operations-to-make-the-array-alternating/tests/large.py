"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def all_equal(rng):
    return {"nums": [42] * N}


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(N)]}


def noisy_zigzag(rng):
    # Two values alternate, and about one position in twenty is overwritten with a random value.
    nums = [7 if i % 2 == 0 else 9 for i in range(N)]
    for _ in range(N // 20):
        nums[rng.int(0, N - 1)] = rng.int(1, 100_000)
    return {"nums": nums}
