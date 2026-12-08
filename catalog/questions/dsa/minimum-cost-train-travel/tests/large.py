# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 400
FILL = 10000


def random_matrix(rng):
    # Tickets above the diagonal are random; filler below the diagonal is also random, so it must be ignored.
    return {"price": [[rng.int(0, 10_000) for _ in range(N)] for _ in range(N)]}


def full_matrix(rng):
    # Every ticket costs the most allowed, so the best trip is one direct ticket.
    return {"price": [[0 if i == j else FILL for j in range(N)] for i in range(N)]}


def cheap_steps(rng):
    # Hops to the next station are cheap; every longer ticket is expensive.
    price = [[FILL] * N for _ in range(N)]
    for i in range(N):
        price[i][i] = 0
        for j in range(i + 1, N):
            price[i][j] = rng.int(1, 50) if j == i + 1 else rng.int(9_000, 10_000)
    return {"price": price}
