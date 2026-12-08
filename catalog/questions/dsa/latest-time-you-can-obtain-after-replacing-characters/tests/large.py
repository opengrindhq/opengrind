"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mask(rng):
    hour = rng.int(0, 11)
    minute = rng.int(0, 59)
    chars = list("%02d:%02d" % (hour, minute))
    for position in (0, 1, 3, 4):
        if rng.int(0, 1) == 1:
            chars[position] = "?"
    return {"s": "".join(chars)}
