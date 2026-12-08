"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_max(rng):
    seen = set()
    out = []
    while len(out) < 10:
        s = "".join("01"[rng.int(0, 1)] for _ in range(100))
        if s not in seen:
            seen.add(s)
            out.append(s)
    return {"strings": out}


def prefixed_index(rng):
    # The first four characters are the index in binary, so all ten strings are distinct.
    out = []
    for i in range(10):
        head = format(i, '04b')
        tail = "".join(str(rng.int(0, 1)) for _ in range(96))
        out.append(head + tail)
    rng.shuffle(out)
    return {"strings": out}


def repeated_columns(rng):
    # Each of the 100 positions copies one of six random columns, so many positions are repeats.
    while True:
        base = [[rng.int(0, 1) for _ in range(10)] for _ in range(6)]
        picks = [rng.int(0, 5) for _ in range(100)]
        rows = ["".join(str(base[p][i]) for p in picks) for i in range(10)]
        if len(set(rows)) == 10:
            return {"strings": rows}
