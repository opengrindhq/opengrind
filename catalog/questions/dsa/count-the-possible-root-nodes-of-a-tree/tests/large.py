"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def path_tree(rng):
    # A long path with shuffled labels: the deepest tree allowed, so the walk must not recurse.
    labels = list(range(N))
    rng.shuffle(labels)
    edges = [[labels[i], labels[i + 1]] for i in range(N - 1)]
    guesses = [[a, b] if rng.int(0, 1) == 0 else [b, a] for a, b in edges]
    return {"edges": edges, "guesses": guesses, "k": rng.int(0, N // 2)}


def random_tree(rng):
    labels = list(range(N))
    rng.shuffle(labels)
    edges = []
    for i in range(1, N):
        edges.append([labels[i], labels[rng.int(0, i - 1)]])
    guesses = [[a, b] if rng.int(0, 1) == 0 else [b, a] for a, b in edges]
    return {"edges": edges, "guesses": guesses, "k": rng.int(0, N // 3)}


def star_tree(rng):
    # One hub joined to every other node. Sixty thousand of its edges carry a guess.
    center = rng.int(0, N - 1)
    leaves = [v for v in range(N) if v != center]
    edges = [[center, v] for v in leaves]
    picked = rng.sample(edges, 60000)
    guesses = [[a, b] if rng.int(0, 1) == 0 else [b, a] for a, b in picked]
    return {"edges": edges, "guesses": guesses, "k": rng.int(20000, 60000)}
