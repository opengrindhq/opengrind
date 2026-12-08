"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30000


def _relabel(rng, n, pairs):
    # Vertex numbers are shuffled, so the input does not reveal the shape by its order.
    perm = list(range(n))
    rng.shuffle(perm)
    return [[perm[a], perm[b]] for a, b in pairs]


def random_tree(rng):
    # Each new vertex hangs off a random earlier vertex, which gives a shallow random tree.
    pairs = [[rng.int(0, i - 1), i] for i in range(1, N)]
    coins = [1 if rng.int(0, 2) == 0 else 0 for _ in range(N)]
    return {"coins": coins, "edges": _relabel(rng, N, pairs)}


def long_path(rng):
    # One straight path through every vertex, with three coins at random places along it.
    pairs = [[i, i + 1] for i in range(N - 1)]
    coins = [0] * N
    for v in rng.sample(range(N), 3):
        coins[v] = 1
    return {"coins": coins, "edges": _relabel(rng, N, pairs)}


def broom(rng):
    # A path of 15,000 vertices ending in a bushy binary tree of 15,000 vertices, with coins on the
    # far end of the path and on 30 random vertices of the bushy part.
    half = N // 2
    pairs = [[i, i + 1] for i in range(half - 1)]
    pairs.append([half - 1, half])
    for k in range(1, N - half):
        pairs.append([half + (k - 1) // 2, half + k])
    coins = [0] * N
    coins[0] = 1
    for v in rng.sample(range(half, N), 30):
        coins[v] = 1
    return {"coins": coins, "edges": pairs}
