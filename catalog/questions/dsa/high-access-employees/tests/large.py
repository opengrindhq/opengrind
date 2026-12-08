"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_log(rng):
    # A small pool of names with accesses scattered over the day, so some employees qualify and some do not.
    names = ["ash", "bee", "cal", "dan", "eve", "fox", "gus", "hal", "ivy", "jay", "kai", "lou"]
    entries = []
    for _ in range(100):
        minute = rng.int(0, 1439)
        entries.append([names[rng.int(0, 11)], "%02d%02d" % (minute // 60, minute % 60)])
    return {"access_times": entries}


def clustered_log(rng):
    # Ten employees with ten accesses each, all inside one hour: every one of them qualifies.
    names = ["ava", "ben", "cruz", "dia", "eli", "fay", "gil", "hana", "ian", "jo"]
    entries = []
    for person in range(10):
        start = rng.int(0, 1380)  # the hour stays within the day
        for _ in range(10):
            minute = start + rng.int(0, 59)
            entries.append([names[person], "%02d%02d" % (minute // 60, minute % 60)])
    return {"access_times": entries}


def same_moment(rng):
    # One employee at the same minute a hundred times: the most accesses the log can hold.
    return {"access_times": [["zed", "1200"] for _ in range(100)]}
