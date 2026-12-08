"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def clock(minute):
    return f"{minute // 60:02d}:{minute % 60:02d}"


def random_times(rng):
    # 20,000 random times. A day has only 1440 minutes, so repeats are certain.
    return {"time_points": [clock(rng.int(0, 1439)) for _ in range(20_000)]}


def every_minute(rng):
    # Every minute of the day once, in a random order.
    minutes = list(range(1440))
    rng.shuffle(minutes)
    return {"time_points": [clock(m) for m in minutes]}
