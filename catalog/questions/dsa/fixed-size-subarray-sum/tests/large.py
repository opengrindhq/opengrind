N = 100_000


def random_row(rng):
    arr = [rng.int(-10_000, 10_000) for _ in range(N)]
    k = rng.int(1, N // 2)
    start = rng.int(0, N - k)
    target = sum(arr[start:start + k])
    return {"arr": arr, "k": k, "target": target}


def no_answer_row(rng):
    # A run of 50,000 values is at most 5 * 10^8, so a target of 10^9 can't be reached.
    arr = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"arr": arr, "k": 50_000, "target": 1_000_000_000}


def full_row(rng):
    # Every element at the limit: the whole array is the only run, and it sums to 10^9.
    return {"arr": [10_000] * N, "k": N, "target": 1_000_000_000}
