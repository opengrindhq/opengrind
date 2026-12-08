"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def one_pair(rng):
    # Every value is negative except two positive values that add up to the target, so that pair is the only answer.
    nums = [rng.int(-10**9, -1) for _ in range(N)]
    a = rng.int(1, 5 * 10**8)
    b = rng.int(1, 5 * 10**8)
    # The pair sits near the end, so a scan from the front has to get almost everything.
    i = rng.int(N - 60, N - 2)
    j = rng.int(i + 1, N - 1)
    nums[i] = a
    nums[j] = b
    return {"nums": nums, "target": a + b}


def opposite_limits(rng):
    # Positive values below one billion, plus one billion and minus one billion: only that pair sums to zero.
    nums = [rng.int(1, 10**9 - 1) for _ in range(N)]
    i = rng.int(0, 59)
    j = rng.int(60, N - 1)
    nums[i] = -10**9
    nums[j] = 10**9
    return {"nums": nums, "target": 0}
