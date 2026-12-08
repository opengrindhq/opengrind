"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
LOW = -2_147_483_648
HIGH = 2_147_483_647


def descending_run(rng):
    # Falls strictly from the top of the range, so no three values can rise.
    return {"nums": [HIGH - i * 10_000 for i in range(N)]}


def late_triple(rng):
    # Every value is 7 except the last two, which climb: the only rising triple sits at the very end.
    nums = [7] * N
    nums[-2] = 8
    nums[-1] = 9
    return {"nums": nums}


def random_values(rng):
    return {"nums": [rng.int(LOW, HIGH) for _ in range(N)]}
