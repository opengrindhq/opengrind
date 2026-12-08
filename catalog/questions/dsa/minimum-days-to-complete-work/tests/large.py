N = 100_000


def random_big(rng):
    day1 = [rng.int(2, 1_000_000_000) for _ in range(N)]
    day2 = [rng.int(1, d - 1) for d in day1]
    return {"day1": day1, "day2": day2}


def full_big(rng):
    # Every day1 at the limit, so many works share the largest day.
    day1 = [1_000_000_000] * N
    day2 = [rng.int(1, 999_999_999) for _ in range(N)]
    return {"day1": day1, "day2": day2}


def rising_big(rng):
    # day1 rises steadily from 10000 to 900001000.
    day1 = [10_000 + i * 9_000 for i in range(N)]
    day2 = [rng.int(1, d - 1) for d in day1]
    return {"day1": day1, "day2": day2}
