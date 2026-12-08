# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def chain_row(rng):
    order = list(range(100))
    rng.shuffle(order)
    return dict(n=100, winners=order[:-1], losers=order[1:])


def sparse_row(rng):
    order = list(range(100))
    rng.shuffle(order)
    pos = [0] * 100
    for idx, p in enumerate(order):
        pos[p] = idx
    all_pairs = [(a, b) for a in range(100) for b in range(a + 1, 100)]
    chosen = rng.sample(all_pairs, 60)
    winners = []
    losers = []
    for a, b in chosen:
        if pos[a] < pos[b]:
            winners.append(a)
            losers.append(b)
        else:
            winners.append(b)
            losers.append(a)
    return dict(n=100, winners=winners, losers=losers)


def dense_row(rng):
    order = list(range(100))
    rng.shuffle(order)
    winners = []
    losers = []
    for x in range(100):
        for y in range(x + 1, 100):
            winners.append(order[x])
            losers.append(order[y])
    return dict(n=100, winners=winners, losers=losers)
