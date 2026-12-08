"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def _valid_characters(rng):
    # Complete characters of every length, followed by one-byte characters to reach exactly N bytes.
    data = []
    while len(data) < N - 4:
        kind = rng.int(0, 3)
        if kind == 0:
            data.append(rng.int(0, 127))
        elif kind == 1:
            data += [rng.int(192, 223), rng.int(128, 191)]
        elif kind == 2:
            data += [rng.int(224, 239), rng.int(128, 191), rng.int(128, 191)]
        else:
            data += [rng.int(240, 247), rng.int(128, 191), rng.int(128, 191), rng.int(128, 191)]
    while len(data) < N:
        data.append(rng.int(0, 127))
    return data


def long_valid(rng):
    return {"data": _valid_characters(rng)}


def long_truncated(rng):
    # The same long run, but the last byte is a two-byte leader with nothing after it.
    data = _valid_characters(rng)
    data[-1] = 192
    return {"data": data}


def random_bytes(rng):
    return {"data": [rng.int(0, 255) for _ in range(N)]}
