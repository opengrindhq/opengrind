N = 100_000


def random_medium(rng):
    n = 1000
    values = [rng.int(1, 1_000_000_000) for _ in range(n)]
    return {"values": values, "cycle_start": rng.int(0, n - 2), "steps": rng.int(1, 1_000_000_000)}


def random_max(rng):
    values = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"values": values, "cycle_start": rng.int(0, N - 2), "steps": 1_000_000_000}


def max_tail(rng):
    values = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"values": values, "cycle_start": N - 2, "steps": N}
