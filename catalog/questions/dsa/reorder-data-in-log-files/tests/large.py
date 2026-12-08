"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _ids(rng):
    # Unique identifiers: a letter, then digits.
    return ["k" + str(v) for v in rng.sample(range(1000), N)]


def _letters(rng):
    # A few words over a three-letter alphabet, so texts repeat and ties happen.
    words = []
    for _ in range(rng.int(1, 8)):
        words.append("".join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(1, 6))))
    return " ".join(words)


def _digits(rng):
    return " ".join(str(rng.int(0, 999)) for _ in range(rng.int(1, 8)))


def mixed_logs(rng):
    ids = _ids(rng)
    logs = []
    for i in range(N):
        if rng.int(0, 1) == 0:
            logs.append(ids[i] + " " + _letters(rng))
        else:
            logs.append(ids[i] + " " + _digits(rng))
    return {"logs": logs}


def same_text_logs(rng):
    # Every word line has the same text, so only the identifiers decide the order.
    ids = _ids(rng)
    return {"logs": [ids[i] + " alpha beta" for i in range(N)]}


def digit_logs(rng):
    # Only number lines: the input order must come back unchanged.
    ids = _ids(rng)
    return {"logs": [ids[i] + " " + _digits(rng) for i in range(N)]}
