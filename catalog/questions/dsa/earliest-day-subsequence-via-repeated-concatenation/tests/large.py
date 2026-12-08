# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_pair(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    t = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"s": s, "t": t}


def one_a_per_copy(rng):
    # Only the last letter of S is an a, so each day adds exactly one a to the string.
    return {"s": "b" * (N - 1) + "a", "t": "a" * N}


def no_answer_large(rng):
    # The first letter of T never appears in S, so the answer is -1.
    rest = "".join(chr(97 + rng.int(0, 25)) for _ in range(N - 1))
    return {"s": "a" * N, "t": "b" + rest}
