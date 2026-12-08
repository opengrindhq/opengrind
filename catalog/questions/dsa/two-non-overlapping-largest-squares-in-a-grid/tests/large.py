N = 300
M = 300


def big_random(rng):
    return {"grid": [[rng.int(1, 10) <= 9 for _ in range(M)] for _ in range(N)]}


def big_full(rng):
    return {"grid": [[True] * M for _ in range(N)]}


def big_stripes(rng):
    # Every fourth row is blocked, so squares are at most 3 tall. Some columns are also blocked, but they do not change the answer.
    return {"grid": [[(r % 4 != 3) and (c % 37 != 20) for c in range(M)] for r in range(N)]}


def big_sparse(rng):
    return {"grid": [[rng.int(1, 10) <= 3 for _ in range(M)] for _ in range(N)]}
