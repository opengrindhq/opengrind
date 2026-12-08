"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N1 = 1000
N2 = 100_000


def busy_calls(rng):
    nums1 = [rng.int(1, 1000) for _ in range(N1)]
    nums2 = [rng.int(1, 100000) for _ in range(N2)]
    calls, inputs = ["FindSumPairs"], [[nums1, nums2]]
    for _ in range(1000):
        calls += ["add", "count"]
        inputs += [[rng.int(0, N2 - 1), rng.int(1, 100000)], [rng.int(2, 101000)]]
    return {"calls": calls, "inputs": inputs}


def same_values(rng):
    # Every nums1 value is 7, so each count with a total of 10 pairs with every 3 in nums2 until an add changes it.
    nums1 = [7] * N1
    nums2 = [3] * N2
    calls, inputs = ["FindSumPairs"], [[nums1, nums2]]
    for _ in range(500):
        calls += ["count", "add"]
        inputs += [[10], [rng.int(0, N2 - 1), 1]]
    return {"calls": calls, "inputs": inputs}


def wide_values(rng):
    nums1 = [rng.int(1, 1000000000) for _ in range(N1)]
    nums2 = [rng.int(1, 100000) for _ in range(N2)]
    calls, inputs = ["FindSumPairs"], [[nums1, nums2]]
    for _ in range(1000):
        calls += ["add", "count"]
        inputs += [[rng.int(0, N2 - 1), 1], [rng.int(1, 1000000000)]]
    return {"calls": calls, "inputs": inputs}
