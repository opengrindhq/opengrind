N = 100000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def pairs_row(rng):
    letters = [LETTERS[i % 3] for i in range(N // 2)]
    return {"s": "".join(c * 2 for c in letters)}


def random_runs(rng):
    parts = []
    total = 0
    idx = 0
    while total < N:
        idx = (idx + rng.int(1, 25)) % 26
        k = rng.int(1, 6)
        parts.append(LETTERS[idx] * k)
        total += k
    return {"s": "".join(parts)[:N]}


def long_run(rng):
    return {"s": "a" * N}
