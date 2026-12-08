N = 100_000


def star_hub(rng):
    ratings = [rng.int(0, 1_000_000) for _ in range(N)]
    edges = [[0, i] for i in range(1, N)]
    return {"ratings": ratings, "edges": edges, "target": 0, "k": 10}


def random_links(rng):
    ratings = [rng.int(0, 1_000_000) for _ in range(N)]
    seen = set()
    edges = []
    while len(edges) < 200_000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    target = rng.int(0, N - 1)
    k = rng.int(1, 100)
    return {"ratings": ratings, "edges": edges, "target": target, "k": k}


def tied_hub(rng):
    ratings = [1_000_000] * N
    others = [i for i in range(N) if i != 5]
    rng.shuffle(others)
    edges = [[o, 5] for o in others[:50_000]]
    return {"ratings": ratings, "edges": edges, "target": 5, "k": 1000}
