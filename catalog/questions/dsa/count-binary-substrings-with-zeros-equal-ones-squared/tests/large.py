# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 20_000


def random_short(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(37))}


def random_bits(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N))}


def mostly_zeros(rng):
    # About one character in ten is a 1, so many substrings come close to qualifying.
    return {"s": "".join("1" if rng.int(0, 9) == 0 else "0" for _ in range(N))}


def all_ones(rng):
    # No substring can qualify: a zero count of zero would need an empty substring.
    return {"s": "1" * N}
