"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def random_users(rng):
    logs = [[rng.int(1, 40) * 1_000_000, rng.int(1, 100_000)] for _ in range(N)]
    return {"logs": logs, "k": 100_000}


def one_busy_user(rng):
    # One user acts in every minute from 1 to N, in a shuffled order.
    minutes = list(range(1, N + 1))
    rng.shuffle(minutes)
    return {"logs": [[1_000_000_000, m] for m in minutes], "k": N}


def many_users_once(rng):
    ids = rng.sample(range(0, 10**9 + 1), N)
    return {"logs": [[user, rng.int(1, 100_000)] for user in ids], "k": 1}
