N = 5000


def big_random(rng):
    arr = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    return {"arr": arr, "k": rng.int(1, N - 1)}


def big_ordered(rng):
    arr = [i * 400_000 - 1_000_000_000 for i in range(N)]
    return {"arr": arr, "k": rng.int(1, N - 1)}


def big_last_k(rng):
    arr = [N - i for i in range(N)]
    return {"arr": arr, "k": N - 1}
