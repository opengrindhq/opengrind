"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200
K = 200


def random_tour(rng):
    stay = [[rng.int(1, 100) for _ in range(N)] for _ in range(K)]
    travel = [[0 if i == j else rng.int(0, 100) for j in range(N)] for i in range(N)]
    return {"n": N, "k": K, "stay_score": stay, "travel_score": travel}


def all_hundred(rng):
    # Every stay and every move is worth the most, so the answer is the largest possible.
    return {
        "n": N,
        "k": K,
        "stay_score": [[100] * N for _ in range(K)],
        "travel_score": [[0 if i == j else 100 for j in range(N)] for i in range(N)],
    }


def moving_pays(rng):
    # Stays are worth little and moves a lot, so the best journey keeps moving.
    stay = [[rng.int(1, 10) for _ in range(N)] for _ in range(K)]
    travel = [[0 if i == j else rng.int(90, 100) for j in range(N)] for i in range(N)]
    return {"n": N, "k": K, "stay_score": stay, "travel_score": travel}
