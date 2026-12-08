# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_pairs(rng):
    colors = [rng.int(0, 9) for _ in range(N)]
    costs = [rng.int(0, 10_000) for _ in range(N)]
    pairs = []
    for _ in range(N):
        a = rng.int(0, N - 1)
        pairs.append([a, (a + rng.int(1, N - 1)) % N])
    return {"colors": colors, "costs": costs, "pairs": pairs}


def chain_row(rng):
    # One long chain: every sock is tied to the next one.
    colors = [rng.int(0, 5) for _ in range(N)]
    costs = [rng.int(0, 10_000) for _ in range(N)]
    pairs = [[i, i + 1] for i in range(N - 1)]
    return {"colors": colors, "costs": costs, "pairs": pairs}


def paired_blocks(rng):
    # Separate pairs, one sock of each pair at the largest color, every repaint at the limit.
    colors = [1_000_000_000 if i % 2 else 0 for i in range(N)]
    costs = [10_000] * N
    pairs = [[2 * i, 2 * i + 1] for i in range(N // 2)]
    return {"colors": colors, "costs": costs, "pairs": pairs}
