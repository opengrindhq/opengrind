"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100_000


def random_keys(rng):
    keys = []
    values = []
    for _ in range(N):
        keys.append(LETTERS[rng.int(0, 25)] + LETTERS[rng.int(0, 25)])
        values.append(rng.int(-1_000_000_000, 1_000_000_000))
    return {"keys": keys, "values": values}


def small_values(rng):
    # Ten keys and tiny values: many totals land on zero.
    keys = []
    values = []
    for _ in range(N):
        keys.append(LETTERS[rng.int(0, 9)])
        values.append(rng.int(-2, 2))
    return {"keys": keys, "values": values}


def distinct_keys(rng):
    # 100,000 different four-letter keys in shuffled order, with values drawn from the full allowed range.
    keys = []
    for i in range(N):
        s = ""
        for j in range(4):
            s += LETTERS[(i // 26 ** j) % 26]
        keys.append(s)
    rng.shuffle(keys)
    values = []
    for _ in range(N):
        values.append(rng.int(-1_000_000_000, 1_000_000_000))
    return {"keys": keys, "values": values}
