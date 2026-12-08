"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_key(rng):
    # Random answers, with a budget anywhere from one change to the whole key.
    key = "".join("TF"[rng.int(0, 1)] for _ in range(N))
    return {"answer_key": key, "k": rng.int(1, 2_000)}


def random_key_small_budget(rng):
    # Random answers with only a handful of changes allowed.
    key = "".join("TF"[rng.int(0, 1)] for _ in range(N))
    return {"answer_key": key, "k": rng.int(1, 5)}


def all_true(rng):
    # Every answer is T and the budget is the whole key: the longest possible run.
    return {"answer_key": "T" * N, "k": N}


def alternating(rng):
    # T and F alternate all the way, and one change is allowed.
    return {"answer_key": "TF" * (N // 2), "k": 1}
