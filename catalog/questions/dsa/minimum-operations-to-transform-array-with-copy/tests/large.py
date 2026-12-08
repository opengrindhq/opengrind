N = 100_000


def random_big(rng):
    a = [rng.int(0, 1_000_000_000) for _ in range(N)]
    b = [rng.int(0, 1_000_000_000) for _ in range(N + 1)]
    return {'a': a, 'b': b}


def rising_big(rng):
    # Both arrays rise steadily, so the sorted order matches the input order.
    return {'a': [i * 10_000 for i in range(N)], 'b': [i * 9_999 + 1 for i in range(N + 1)]}


def full_big(rng):
    # One zero among many largest values: the copy must cover a full gap of 10^9.
    b = [0] + [1_000_000_000] * N
    rng.shuffle(b)
    return {'a': [1_000_000_000] * N, 'b': b}
