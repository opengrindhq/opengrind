# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_valid(rng):
    top = [rng.int(0, 1) for _ in range(N)]
    bottom = [rng.int(0, 1) for _ in range(N)]
    counts = [a + b for a, b in zip(top, bottom)]
    return {"column_counts": counts, "top": sum(top), "bottom": sum(bottom)}


def all_two(rng):
    return {"column_counts": [2] * N, "top": N, "bottom": N}


def even_ones(rng):
    # Every column has one house, so many splits fit; the checker accepts any of them.
    return {"column_counts": [1] * N, "top": N // 2, "bottom": N - N // 2}
