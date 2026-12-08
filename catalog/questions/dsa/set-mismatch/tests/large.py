"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10000


def _broken(dup, missing, shuffle, rng):
    # Every value from 1 to N once, except that `missing` is gone and `dup` is added a second time.
    values = [v for v in range(1, N + 1) if v != missing]
    values.append(dup)
    if shuffle:
        rng.shuffle(values)
    else:
        values.sort()
    return {"nums": values}


def _pick_pair(rng):
    missing = rng.int(1, N)
    dup = rng.int(1, N)
    while dup == missing:
        dup = rng.int(1, N)
    return dup, missing


def random_mismatch(rng):
    dup, missing = _pick_pair(rng)
    return _broken(dup, missing, True, rng)


def top_error(rng):
    # The largest value is the one repeated and the smallest is the one lost: both ends of the range.
    return _broken(N, 1, True, rng)


def sorted_error(rng):
    dup, missing = _pick_pair(rng)
    return _broken(dup, missing, False, rng)
