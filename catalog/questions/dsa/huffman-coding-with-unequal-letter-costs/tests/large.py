N = 50


def random_small(rng):
    n = rng.int(3, 12)
    ws = [rng.int(1, 100) for _ in range(n)]
    s = sum(ws)
    return {"probs": [w / s for w in ws]}


def random_mid(rng):
    n = rng.int(15, 30)
    ws = [rng.int(1, 1000) for _ in range(n)]
    s = sum(ws)
    return {"probs": [w / s for w in ws]}


def random_row(rng):
    ws = [rng.int(1, 1000) for _ in range(N)]
    s = sum(ws)
    return {"probs": [w / s for w in ws]}


def skewed_row(rng):
    # Weights halve at every step, so a few symbols carry nearly all the probability.
    ws = [2 ** (N - i) for i in range(N)]
    rng.shuffle(ws)
    s = sum(ws)
    return {"probs": [w / s for w in ws]}


def uniform_row(rng):
    # Every symbol equally likely at the largest size.
    return {"probs": [1 / N] * N}
