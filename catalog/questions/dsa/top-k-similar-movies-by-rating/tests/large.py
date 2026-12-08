# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_graph(rng):
    ratings = [rng.int(0, 10_000) for _ in range(N)]
    # Each movie after the first links to a random earlier movie, so every movie is connected.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"ratings": ratings, "edges": edges, "target": rng.int(0, N - 1), "k": rng.int(1, N)}


def path_graph(rng):
    # One long chain with shuffled movie numbers, so the answer is found only by walking the whole chain.
    order = list(range(N))
    rng.shuffle(order)
    ratings = [rng.int(0, 10_000) for _ in range(N)]
    edges = [[order[i], order[i + 1]] for i in range(N - 1)]
    return {"ratings": ratings, "edges": edges, "target": order[0], "k": 1_000}


def star_graph(rng):
    # Every movie has the top rating and links to movie 0, so every tie is broken by number.
    ratings = [10_000] * N
    edges = [[0, i] for i in range(1, N)]
    return {"ratings": ratings, "edges": edges, "target": 0, "k": 500}
