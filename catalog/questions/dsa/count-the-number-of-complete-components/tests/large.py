"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_half(rng):
    # Each possible link is present with probability one half.
    edges = [[i, j] for i in range(N) for j in range(i + 1, N) if rng.int(0, 1) == 1]
    return {"n": N, "edges": edges}


def ten_blocks(rng):
    # Ten groups of five vertices, each fully linked, with the labels shuffled.
    labels = list(range(N))
    rng.shuffle(labels)
    edges = []
    for b in range(10):
        members = labels[5 * b:5 * b + 5]
        for i in range(5):
            for j in range(i + 1, 5):
                edges.append([members[i], members[j]])
    return {"n": N, "edges": edges}


def dense_minus_one(rng):
    # Every possible link except the one between vertices 0 and 1.
    edges = [[i, j] for i in range(N) for j in range(i + 1, N) if (i, j) != (0, 1)]
    return {"n": N, "edges": edges}
