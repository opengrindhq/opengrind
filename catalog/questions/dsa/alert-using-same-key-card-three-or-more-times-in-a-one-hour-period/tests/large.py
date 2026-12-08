"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _clock(minute):
    return "%02d:%02d" % (minute // 60, minute % 60)


def _name(rng):
    return "".join(chr(rng.int(97, 122)) for _ in range(rng.int(1, 10)))


def _distinct_names(rng, count):
    names, seen = [], set()
    while len(names) < count:
        name = _name(rng)
        if name not in seen:
            seen.add(name)
            names.append(name)
    return names


def crowded_day(rng):
    # 70 workers, each with every minute of the day as a use: 100,800 pairs, shuffled, first 100,000 kept.
    names = _distinct_names(rng, 70)
    pairs = [(name, _clock(minute)) for name in names for minute in range(1440)]
    rng.shuffle(pairs)
    pairs = pairs[:N]
    return {"key_name": [p[0] for p in pairs], "key_time": [p[1] for p in pairs]}


def sparse_day(rng):
    # 4,000 workers and random times over the day; every (name, time) pair is used at most once.
    names = _distinct_names(rng, 4000)
    used = set()
    key_name, key_time = [], []
    while len(key_name) < N:
        name = names[rng.int(0, len(names) - 1)]
        clock = _clock(rng.int(0, 1439))
        if (name, clock) in used:
            continue
        used.add((name, clock))
        key_name.append(name)
        key_time.append(clock)
    return {"key_name": key_name, "key_time": key_time}
