# Each quote is built from a hidden value per currency: one unit of a buys value[b] / value[a] of b.
# That keeps every chain consistent, so the true rate is value[target] / value[source].

N = 100000


def random_tree(rng):
    values = [rng.int(1, 100) for _ in range(N)]
    labels = list(range(N))
    rng.shuffle(labels)
    pairs = []
    rates = []
    for i in range(1, N):
        parent = labels[rng.int(0, i - 1)]
        child = labels[i]
        pairs.append([parent, child])
        rates.append(values[child] / values[parent])
    return {"n": N, "pairs": pairs, "rates": rates, "source": rng.int(0, N - 1), "target": rng.int(0, N - 1)}


def long_chain(rng):
    values = [rng.int(1, 100) for _ in range(N)]
    pairs = [[i, i + 1] for i in range(N - 1)]
    rates = [values[i + 1] / values[i] for i in range(N - 1)]
    return {"n": N, "pairs": pairs, "rates": rates, "source": rng.int(0, 10), "target": rng.int(N - 11, N - 1)}


def star(rng):
    values = [rng.int(1, 100) for _ in range(N)]
    pairs = [[0, i] for i in range(1, N)]
    rates = [values[i] / values[0] for i in range(1, N)]
    return {"n": N, "pairs": pairs, "rates": rates, "source": rng.int(1, N - 1), "target": rng.int(1, N - 1)}
