"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_tree(rng):
    # Each node after the first hangs off a random earlier node: a random tree at the size limit.
    nums = [rng.int(0, 1_000_000_000) for _ in range(N)]
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"nums": nums, "k": rng.int(1, 1_000_000_000), "edges": edges}


def all_even_chain(rng):
    # Every value is even and k = 1, so every node gains from the XOR. 19,999 gains is an odd count.
    nums = [2 * rng.int(0, 499_999_999) for _ in range(N - 1)]
    edges = [[i, i + 1] for i in range(N - 2)]
    return {"nums": nums, "k": 1, "edges": edges}


def star_big_k(rng):
    # A star with the largest k: every edge touches the centre node 0.
    nums = [rng.int(0, 1_000_000_000) for _ in range(N)]
    edges = [[0, i] for i in range(1, N)]
    return {"nums": nums, "k": 1_000_000_000, "edges": edges}
