# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_string(rng):
    return {"s": ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def cycling_alphabet(rng):
    # 99,999 letters, an odd length, so the last character has no partner.
    return {"s": ''.join(chr(97 + i % 26) for i in range(N - 1))}


def all_same(rng):
    return {"s": 'z' * N}
