"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def random_max(rng):
    return {"arr": [rng.int(0, N - 1) for _ in range(N)]}


def cycle_max(rng):
    # Shuffle the slots, then link them into one cycle that visits every slot.
    order = list(range(N))
    rng.shuffle(order)
    arr = [0] * N
    for k in range(N):
        arr[order[k]] = order[(k + 1) % N]
    return {"arr": arr}


def top_max(rng):
    return {"arr": [N - 1] * N}
