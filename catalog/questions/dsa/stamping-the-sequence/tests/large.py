"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_valid(rng):
    # Press a random stamp so that every spot is covered, then read the row back as the target.
    m = rng.int(2, 12)
    stamp = "".join(chr(97 + rng.int(0, 4)) for _ in range(m))
    starts = list(range(0, N - m + 1, m)) + [N - m]
    starts += [rng.int(0, N - m) for _ in range(150)]
    row = ["?"] * N
    for start in starts:
        row[start:start + m] = list(stamp)
    return {"stamp": stamp, "target": "".join(row)}


def random_impossible(rng):
    # The stamp uses only a to m, and the target has one z, which no press can make.
    m = rng.int(2, 12)
    stamp = "".join(chr(97 + rng.int(0, 12)) for _ in range(m))
    target = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    target[rng.int(0, N - 1)] = "z"
    return {"stamp": stamp, "target": "".join(target)}


def full_length(rng):
    stamp = "".join(chr(97 + rng.int(0, 2)) for _ in range(N))
    return {"stamp": stamp, "target": stamp}
