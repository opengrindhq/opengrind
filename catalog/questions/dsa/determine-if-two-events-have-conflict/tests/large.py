"""Generators for the random tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs_a(rng):
    start1 = rng.int(0, 1439)
    end1 = rng.int(start1, 1439)
    start2 = rng.int(0, 1439)
    end2 = rng.int(start2, 1439)
    return {
        "event1": ["%02d:%02d" % (start1 // 60, start1 % 60), "%02d:%02d" % (end1 // 60, end1 % 60)],
        "event2": ["%02d:%02d" % (start2 // 60, start2 % 60), "%02d:%02d" % (end2 // 60, end2 % 60)],
    }


def random_pairs_b(rng):
    # Both events start late in the day, so they sit close together and clashes are common.
    start1 = rng.int(1300, 1439)
    end1 = rng.int(start1, 1439)
    start2 = rng.int(1300, 1439)
    end2 = rng.int(start2, 1439)
    return {
        "event1": ["%02d:%02d" % (start1 // 60, start1 % 60), "%02d:%02d" % (end1 // 60, end1 % 60)],
        "event2": ["%02d:%02d" % (start2 // 60, start2 % 60), "%02d:%02d" % (end2 // 60, end2 % 60)],
    }
