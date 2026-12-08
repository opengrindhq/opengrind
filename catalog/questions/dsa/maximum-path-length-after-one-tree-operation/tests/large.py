"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_big(rng):
    labels = list(range(N + 1))
    rng.shuffle(labels)
    first = [[labels[rng.int(0, i - 1)], labels[i]] for i in range(1, N + 1)]
    labels2 = list(range(60001))
    rng.shuffle(labels2)
    second = [[labels2[rng.int(0, i - 1)], labels2[i]] for i in range(1, 60001)]
    return {"first_edges": first, "second_edges": second}


def path_big(rng):
    # Two long paths, so the answer is the two lengths plus one.
    first = [[i, i + 1] for i in range(N)]
    second = [[i, i + 1] for i in range(N // 2)]
    return {"first_edges": first, "second_edges": second}


def star_big(rng):
    # Stars: no path is longer than 2 edges, however many leaves there are.
    first = [[0, i] for i in range(1, N + 1)]
    second = [[0, i] for i in range(1, N // 3 + 1)]
    return {"first_edges": first, "second_edges": second}


def deep_chain(rng):
    first = [[i, i + 1] for i in range(3000)]
    labels = list(range(2001))
    rng.shuffle(labels)
    second = [[labels[i], labels[i + 1]] for i in range(2000)]
    return {"first_edges": first, "second_edges": second}


def random_small(rng):
    a = rng.int(0, 12)
    labels = list(range(a + 1))
    rng.shuffle(labels)
    first = [[labels[rng.int(0, i - 1)], labels[i]] for i in range(1, a + 1)]
    b = rng.int(0, 12)
    labels2 = list(range(b + 1))
    rng.shuffle(labels2)
    second = [[labels2[rng.int(0, i - 1)], labels2[i]] for i in range(1, b + 1)]
    return {"first_edges": first, "second_edges": second}
