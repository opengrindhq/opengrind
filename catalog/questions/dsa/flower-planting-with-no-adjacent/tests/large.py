"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_sparse(rng):
    # Random paths, skipping any that would give a garden a fourth path or repeat a pair.
    n = 10_000
    degree = [0] * (n + 1)
    seen = set()
    paths = []
    for a in range(1, n + 1):
        for _ in range(rng.int(0, 2)):
            b = rng.int(1, n)
            key = (min(a, b), max(a, b))
            if a == b or degree[a] >= 3 or degree[b] >= 3 or key in seen:
                continue
            seen.add(key)
            degree[a] += 1
            degree[b] += 1
            paths.append([a, b])
    return {"n": n, "paths": paths}


def ladder_shuffled(rng):
    # Two rails of 5,000 gardens, with a rung between each pair. Every garden has at most three paths.
    half = 5_000
    n = 2 * half
    label = [0] + rng.sample(range(1, n + 1), n)  # label[i] is the number given to position i
    paths = []
    for i in range(1, half):
        paths.append([label[i], label[i + 1]])
        paths.append([label[half + i], label[half + i + 1]])
    for i in range(1, half + 1):
        paths.append([label[i], label[half + i]])
    return {"n": n, "paths": paths}
