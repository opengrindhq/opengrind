"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
HEX = "0123456789ABCDEF"


def leading_zeros(rng):
    # A long run of zeros, then a short tail that ends in 1: the value stays small and the zeros change nothing.
    tail = "0" + "".join(HEX[rng.int(0, 15)] for _ in range(5)) + "1"
    return {"digits": "0" * (N - 7) + tail, "base": 16}


def invalid_end(rng):
    # Every character is fine for base 10 except the last one, F.
    return {"digits": "0" * (N - 2) + "1F", "base": 10}


def random_bits(rng):
    # A leading 1 and 28 random bits, padded with zeros: the value is between 2^28 and 2^29 - 1.
    bits = "1" + "".join(str(rng.int(0, 1)) for _ in range(28))
    return {"digits": "0" * (N - 29) + bits, "base": 2}
