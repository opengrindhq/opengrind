"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 256 ** 4 - 1


def dotted(value):
    return ".".join(str((value // 256 ** k) % 256) for k in (3, 2, 1, 0))


def build(rng, cuts):
    # Sorted distinct cut points paired up give non-overlapping ranges with gaps between them.
    cuts = sorted(cuts)
    rows = []
    for i in range(0, len(cuts), 2):
        rows.append([cuts[i], cuts[i + 1], "City " + str(rng.int(1, 5_000))])
    rng.shuffle(rows)
    return rows


def as_strings(rows):
    return [[dotted(start), dotted(end), city] for start, end, city in rows]


def many_ranges_hit(rng):
    rows = build(rng, rng.sample(range(TOP + 1), 2 * N))
    start, end, _ = rows[rng.int(0, N - 1)]
    return {"ranges": as_strings(rows), "ip": dotted(rng.int(start, end))}


def many_ranges_gap(rng):
    rows = build(rng, rng.sample(range(TOP + 1), 2 * N))
    ordered = sorted(rows)
    # Pick a gap of at least one free address between two neighbouring ranges.
    for i in range(rng.int(0, N // 2), N - 1):
        if ordered[i][1] + 1 < ordered[i + 1][0]:
            return {"ranges": as_strings(rows), "ip": dotted(ordered[i][1] + 1)}
    return {"ranges": as_strings(rows), "ip": dotted(ordered[-1][1] + 1)}


def many_ranges_top(rng):
    # The last range ends at 255.255.255.255, and the query is that address.
    rows = build(rng, rng.sample(range(TOP), 2 * N - 1) + [TOP])
    return {"ranges": as_strings(rows), "ip": dotted(TOP)}
