"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MONTH_LENGTHS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def random_date(rng):
    month = rng.int(1, 12)
    day = rng.int(1, MONTH_LENGTHS[month - 1])
    return "%02d-%02d" % (month, day)


def random_stays(rng):
    # Sorting two "MM-DD" strings puts them in calendar order, so each arrival comes first.
    alice = sorted([random_date(rng), random_date(rng)])
    bob = sorted([random_date(rng), random_date(rng)])
    return {"arrive_alice": alice[0], "leave_alice": alice[1], "arrive_bob": bob[0], "leave_bob": bob[1]}


def random_stays_again(rng):
    alice = sorted([random_date(rng), random_date(rng)])
    bob = sorted([random_date(rng), random_date(rng)])
    return {"arrive_alice": alice[0], "leave_alice": alice[1], "arrive_bob": bob[0], "leave_bob": bob[1]}
