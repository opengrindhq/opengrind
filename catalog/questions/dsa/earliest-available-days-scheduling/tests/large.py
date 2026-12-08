# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_days(rng):
    occupied = [rng.int(1, 100_000) for _ in range(N)]
    return {"occupied": occupied, "m": rng.int(0, 1_000)}


def one_free_front(rng):
    # Every day from 2 to the limit is blocked, so only day 1 can be booked.
    days = list(range(2, N + 1))
    rng.shuffle(days)
    return {"occupied": days, "m": 1}


def half_blocked(rng):
    # Half the days are blocked; book every free day up to the last blocked one.
    occupied = rng.sample(list(range(1, N + 1)), 50_000)
    free = max(occupied) - len(set(occupied))
    return {"occupied": occupied, "m": free}
