"""Generator for the random hidden tests. Takes the harness's seeded rng and returns the arguments by name."""


def random_pair(rng):
    first = str(rng.int(1, 12)) + ":" + ("%02d" % rng.int(0, 59)) + ("am" if rng.int(0, 1) == 0 else "pm")
    second = str(rng.int(1, 12)) + ":" + ("%02d" % rng.int(0, 59)) + ("am" if rng.int(0, 1) == 0 else "pm")
    return {"times": first + "-" + second}
