"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100
K = 100


def _flights(rng, n, percent):
    flights = [[0] * n for _ in range(n)]
    for i in range(n):
        for j in range(n):
            if i != j and rng.int(1, 100) <= percent:
                flights[i][j] = 1
    return flights


def _days(rng, n, k):
    return [[rng.int(0, 7) for _ in range(k)] for _ in range(n)]


def random_plan(rng):
    return {"flights": _flights(rng, N, 30), "days": _days(rng, N, K)}


def complete_plan(rng):
    flights = [[0 if i == j else 1 for j in range(N)] for i in range(N)]
    return {"flights": flights, "days": [[7] * K for _ in range(N)]}


def chain_plan(rng):
    flights = [[1 if j == i + 1 else 0 for j in range(N)] for i in range(N)]
    return {"flights": flights, "days": _days(rng, N, K)}


def two_cities_long(rng):
    return {"flights": [[0, 1], [1, 0]], "days": _days(rng, 2, K)}


def small_plan(rng):
    return {"flights": _flights(rng, 4, 50), "days": _days(rng, 4, 5)}
