N = 100_000


def random_graph(rng):
    roads = [[rng.int(0, N - 1), rng.int(0, N - 1), rng.int(1, 1000)] for _ in range(N)]
    apple = [rng.int(0, 1_000_000) for _ in range(N)]
    return {"n": N, "roads": roads, "apple_cost": apple, "k": rng.int(1, 10_000)}


def chain_max(rng):
    # One long path in shuffled order, so the cities are not in a neat line by number.
    order = list(range(N))
    rng.shuffle(order)
    roads = [[order[i], order[i + 1], rng.int(1, 1000)] for i in range(N - 1)]
    apple = [rng.int(0, 1_000_000) for _ in range(N)]
    return {"n": N, "roads": roads, "apple_cost": apple, "k": 10_000}


def dense_max(rng):
    # Every road at the top weight and apples near the limit, so the answers stay near 10^6.
    roads = [[rng.int(0, N - 1), rng.int(0, N - 1), 1000] for _ in range(N)]
    apple = [rng.int(999_000, 1_000_000) for _ in range(N)]
    return {"n": N, "roads": roads, "apple_cost": apple, "k": 10_000}
