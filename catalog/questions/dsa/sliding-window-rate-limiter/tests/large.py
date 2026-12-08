# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_requests(rng):
    # 50 users share the traffic, so many of them get refused as their requests pile up.
    user_ids = [rng.int(1, 50) for _ in range(N)]
    times = []
    now = 0
    for _ in range(N):
        now += rng.int(0, 3)
        times.append(now)
    return {"user_ids": user_ids, "times": times, "limit": 2, "window": 100}


def single_user_flood(rng):
    # One user sends every request, so that user is refused early and every later answer is False.
    times = []
    now = 0
    for _ in range(N):
        now += rng.int(0, 9_000)
        times.append(now)
    return {"user_ids": [42] * N, "times": times, "limit": 2, "window": 5_000}


def wide_users(rng):
    # Many distinct user ids at the value limit, with the largest possible window.
    user_ids = [rng.int(0, 1_000_000_000) for _ in range(N)]
    times = []
    now = 0
    for _ in range(N):
        now += rng.int(0, 9_000)
        times.append(now)
    return {"user_ids": user_ids, "times": times, "limit": 100_000, "window": 1_000_000_000}
