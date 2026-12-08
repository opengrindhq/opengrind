"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_network(rng):
    roads = []
    for _ in range(200_000):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 2)
        if b >= a:
            b += 1
        roads.append([a, b, rng.int(0, 10_000)])
    return {"cities": N, "roads": roads, "hospital_cost": rng.int(0, 10_000)}


def chain_network(rng):
    # One long chain of roads through every city, with the hospital price at the limit.
    roads = [[i, i + 1, i % 10_000] for i in range(N - 1)]
    return {"cities": N, "roads": roads, "hospital_cost": 10_000}


def full_cost_network(rng):
    # Every road and every hospital at the limit: ties everywhere and the largest possible answer.
    roads = [[i % N, (i + 1 + i // N) % N, 10_000] for i in range(200_000)]
    return {"cities": N, "roads": roads, "hospital_cost": 10_000}
