"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _days(rng):
    # Distinct days in increasing order, always within 1..10^9: each gap is at most 9,000.
    days, day = [], 1
    for _ in range(N):
        days.append(day)
        day += rng.int(1, 9_000)
    return days


def long_line(rng):
    days = _days(rng)
    points = [[d, d] for d in days]
    rng.shuffle(points)
    return {"stock_prices": points}


def random_points(rng):
    days = _days(rng)
    return {"stock_prices": [[d, rng.int(1, 1_000_000_000)] for d in days]}


def flat_then_rising(rng):
    days = _days(rng)
    half = N // 2
    turn = days[half]
    points = []
    for i, d in enumerate(days):
        if i < half:
            points.append([d, 5])
        else:
            points.append([d, 5 + (d - turn)])
    return {"stock_prices": points}
