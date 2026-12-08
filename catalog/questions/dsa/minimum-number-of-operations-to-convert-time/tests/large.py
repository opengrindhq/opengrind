"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Two random times anywhere in the day, the later one second.
    first = rng.int(0, 1439)
    second = rng.int(first, 1439)
    return {"current": f"{first // 60:02d}:{first % 60:02d}", "correct": f"{second // 60:02d}:{second % 60:02d}"}


def random_close(rng):
    # A later time at most four hours on, so the steps mix all four sizes.
    first = rng.int(0, 1200)
    second = first + rng.int(0, 239)
    return {"current": f"{first // 60:02d}:{first % 60:02d}", "correct": f"{second // 60:02d}:{second % 60:02d}"}
