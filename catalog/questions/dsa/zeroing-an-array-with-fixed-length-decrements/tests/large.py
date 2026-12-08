"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def achievable_mix(rng):
    # Start from zeros, add 60,000 random blocks of length 3 as a difference array, and read the sums.
    k = 3
    diff = [0] * (N + 1)
    for _ in range(60_000):
        start = rng.int(0, N - k)
        diff[start] += 1
        diff[start + k] -= 1
    nums, cur = [], 0
    for i in range(N):
        cur += diff[i]
        nums.append(cur)
    return {"nums": nums, "k": k}


def random_values(rng):
    return {"nums": [rng.int(0, 1_000_000) for _ in range(N)], "k": rng.int(1, 1000)}


def full_length_block(rng):
    return {"nums": [1_000_000] * N, "k": N}
