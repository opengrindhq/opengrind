"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

N = 30_000


def _ops(calls, inputs, nums):
    return {"calls": ["NumArray"] + calls, "inputs": [[nums]] + inputs}


def large_random(rng):
    nums = [rng.int(-100, 100) for _ in range(N)]
    calls, inputs = [], []
    for _ in range(N):
        if rng.int(0, 1) == 0:
            calls.append("update")
            inputs.append([rng.int(0, N - 1), rng.int(-100, 100)])
        else:
            left = rng.int(0, N - 1)
            calls.append("sum_range")
            inputs.append([left, rng.int(left, N - 1)])
    return _ops(calls, inputs, nums)


def large_full_sums(rng):
    # Every value is at the limit, and each query covers almost the whole array.
    calls, inputs = [], []
    for _ in range(N):
        calls.append("sum_range")
        inputs.append([rng.int(0, 99), rng.int(N - 100, N - 1)])
    return _ops(calls, inputs, [100] * N)


def large_update_heavy(rng):
    nums = [rng.int(-100, 100) for _ in range(N)]
    calls, inputs = [], []
    for _ in range(N - 2000):
        calls.append("update")
        inputs.append([rng.int(0, N - 1), rng.int(-100, 100)])
    for _ in range(2000):
        left = rng.int(0, N - 1)
        calls.append("sum_range")
        inputs.append([left, rng.int(left, N - 1)])
    return _ops(calls, inputs, nums)
