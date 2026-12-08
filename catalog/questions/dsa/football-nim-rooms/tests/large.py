N = 100000


def big_random(rng):
    room1 = [rng.int(1, 1000000000) for _ in range(N)]
    room2 = [rng.int(1, 1000000000) for _ in range(N)]
    return {"room1": room1, "room2": room2}


def big_equal(rng):
    # Same baskets shuffled into the other room: equal totals, so the first player cannot win.
    room1 = [rng.int(1, 1000000000) for _ in range(N)]
    room2 = list(room1)
    rng.shuffle(room2)
    return {"room1": room1, "room2": room2}


def big_max(rng):
    # Every basket at the limit; one room has one basket fewer, so the totals differ.
    return {"room1": [1000000000] * N, "room2": [1000000000] * (N - 1)}
