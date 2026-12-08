"""Generators for the tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def small_tournament(rng):
    # A random tournament of 3 to 7 teams. Teams get a random strength order; grid[i][j] is 1 when i ranks higher.
    n = rng.int(3, 7)
    order = list(range(n))
    rng.shuffle(order)
    rank = [0] * n
    for position, team in enumerate(order):
        rank[team] = position
    return {"grid": [[1 if rank[i] < rank[j] else 0 for j in range(n)] for i in range(n)]}


def large_chain(rng):
    # Team 0 beats everyone, team 1 beats everyone after it, and so on: the champion is team 0.
    return {"grid": [[1 if i < j else 0 for j in range(N)] for i in range(N)]}


def large_reverse(rng):
    # The last team beats everyone: the champion is team 99.
    return {"grid": [[1 if i > j else 0 for j in range(N)] for i in range(N)]}


def large_random_tournament(rng):
    # A random strength order over 100 teams.
    order = list(range(N))
    rng.shuffle(order)
    rank = [0] * N
    for position, team in enumerate(order):
        rank[team] = position
    return {"grid": [[1 if rank[i] < rank[j] else 0 for j in range(N)] for i in range(N)]}
