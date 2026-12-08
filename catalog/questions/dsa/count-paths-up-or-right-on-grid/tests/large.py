N = 1000


def random_grid(rng):
    rows = []
    for _ in range(N):
        rows.append("".join("#" if rng.int(1, 10) == 1 else "." for _ in range(N)))
    return {"grid": rows}


def open_grid(rng):
    return {"grid": ["." * N for _ in range(N)]}


def sparse_grid(rng):
    rows = []
    for _ in range(N):
        rows.append("".join("#" if rng.int(1, 50) == 1 else "." for _ in range(N)))
    return {"grid": rows}
