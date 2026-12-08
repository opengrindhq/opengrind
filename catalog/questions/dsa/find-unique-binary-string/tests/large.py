"""Generators for the tests with random or limit-sized inputs. Each takes the harness's seeded `rng`
(catalog/schema/rng.py) and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _bits(value, n):
    return "".join("1" if (value >> (n - 1 - j)) & 1 else "0" for j in range(n))


def random_small(rng):
    n = rng.int(2, 9)
    values = rng.sample(range(2 ** n), n)
    return {"nums": [_bits(v, n) for v in values]}


def max_random(rng):
    values = rng.sample(range(2 ** 16), 16)
    return {"nums": [_bits(v, 16) for v in values]}


def max_with_zero(rng):
    # The all-zero string is always in the list, so it can't be the answer.
    values = rng.sample(range(1, 2 ** 16), 15)
    return {"nums": ["0" * 16] + [_bits(v, 16) for v in values]}


def max_one_hot(rng):
    # Every string with exactly one 1 is listed; the answer has to be one of the other strings.
    values = [1 << k for k in range(16)]
    rng.shuffle(values)
    return {"nums": [_bits(v, 16) for v in values]}
