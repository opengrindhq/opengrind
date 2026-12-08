N = 200_000


def random_bids(rng):
    user_ids = [rng.int(1, 1_000) for _ in range(N)]
    timestamps = []
    t = 0
    for _ in range(N):
        t += rng.int(0, 10)
        timestamps.append(t)
    return {"user_ids": user_ids, "timestamps": timestamps, "k": rng.int(3, 40), "w": rng.int(50, 500)}


def hot_users(rng):
    # Five users bid very often, so many users qualify and drop out again.
    user_ids = [rng.int(1, 5) for _ in range(N)]
    timestamps = []
    t = 0
    for _ in range(N):
        t += rng.int(0, 2)
        timestamps.append(t)
    return {"user_ids": user_ids, "timestamps": timestamps, "k": 1_000, "w": 5_000}


def wide_ids(rng):
    # IDs are multiples of a million, so the largest is exactly 10^9 and users repeat often.
    user_ids = [rng.int(1, 1_000) * 1_000_000 for _ in range(N)]
    timestamps = [i * 5_000 for i in range(N)]
    return {"user_ids": user_ids, "timestamps": timestamps, "k": 2, "w": 1_000_000_000}
