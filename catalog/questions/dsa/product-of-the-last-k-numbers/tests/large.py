"""Generators for the large and medium tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the call sequence. Expected outputs are computed by the build, never written here."""

LIMIT = 2_147_483_647  # the largest 32-bit signed value


def _stream(rng, steps, value_max, zero_percent, phased=None):
    # Random add and get_product calls. A window never asks for more numbers than the stream holds, and the
    # product since the last zero never passes the 32-bit limit, so every product in the tests fits.
    # With `phased`, the first `phased` calls are all adds and every later call is a get_product.
    calls = ["ProductOfNumbers"]
    inputs = [[]]
    length = 0
    segment = 1  # product of the numbers added since the last zero
    for step in range(steps):
        if phased is not None:
            want_get = step >= phased
        else:
            want_get = length > 0 and rng.int(0, 9) >= 4
        if want_get and length:
            calls.append("get_product")
            inputs.append([rng.int(1, length)])
        else:
            if rng.int(0, 99) < zero_percent:
                num = 0
            else:
                num = rng.int(1, value_max)
                if segment * num > LIMIT:
                    num = 1
            segment = 1 if num == 0 else segment * num
            length += 1
            calls.append("add")
            inputs.append([num])
    return {"calls": calls, "inputs": inputs}


def small_stream(rng):
    return _stream(rng, 30, 4, 10)


def random_stream(rng):
    # 20,000 adds, then 20,000 windows that each reach back up to 20,000 numbers.
    return _stream(rng, 40000, 100, 3, phased=20000)


def long_window(rng):
    return _stream(rng, 40000, 2, 0, phased=20000)


def zero_sprinkled(rng):
    return _stream(rng, 40000, 3, 3, phased=20000)
