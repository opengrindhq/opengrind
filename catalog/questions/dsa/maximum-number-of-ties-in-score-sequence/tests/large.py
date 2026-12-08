N = 100_000


def random_walk(rng):
    a = []
    b = []
    x = 0
    y = 0
    for _ in range(N):
        x += rng.int(0, 9_000)
        y += rng.int(0, 9_000)
        a.append(x)
        b.append(y)
    return {'a': a, 'b': b}


def steady_climb(rng):
    # Both players score steadily, so every step adds a new tie range.
    return {'a': [i * 10_000 for i in range(N)], 'b': [i * 9_999 for i in range(N)]}


def parked_max(rng):
    # Every observation at the limit: the largest possible answer.
    return {'a': [1_000_000_000] * N, 'b': [1_000_000_000] * N}
