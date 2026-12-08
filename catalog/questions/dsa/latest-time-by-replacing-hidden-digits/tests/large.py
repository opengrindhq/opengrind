"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _real_time_chars(rng):
    hour = rng.int(0, 23)
    minute = rng.int(0, 59)
    return list("%02d:%02d" % (hour, minute))


def random_hidden(rng):
    chars = _real_time_chars(rng)
    for i in (0, 1, 3, 4):
        if rng.int(0, 1):
            chars[i] = "?"
    return {"time": "".join(chars)}


def hour_hidden(rng):
    chars = _real_time_chars(rng)
    chars[0] = "?"
    chars[1] = "?"
    return {"time": "".join(chars)}


def minutes_hidden(rng):
    chars = _real_time_chars(rng)
    chars[3] = "?"
    chars[4] = "?"
    return {"time": "".join(chars)}
