N = 100_000


def random_dag(rng):
    # Racers in a hidden random order; every pair goes forward in that order, so there is no cycle.
    order = list(range(N))
    rng.shuffle(order)
    pairs = []
    for _ in range(150_000):
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        pairs.append([order[i], order[j]])
    return {"n": N, "pairs": pairs}


def long_chain(rng):
    # One line of racers: each pair links neighbours, so the order is forced.
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "pairs": [[order[i], order[i + 1]] for i in range(N - 1)]}


def closed_loop(rng):
    # The same line, closed back on itself: the pairs contradict each other.
    order = list(range(N))
    rng.shuffle(order)
    pairs = [[order[i], order[i + 1]] for i in range(N - 1)]
    pairs.append([order[N - 1], order[0]])
    return {"n": N, "pairs": pairs}
