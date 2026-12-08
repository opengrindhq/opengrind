"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _random_company(rng, n):
    # Employees are shuffled, then each one after the first reports to a random earlier one.
    order = list(range(n))
    rng.shuffle(order)
    manager = [-1] * n
    for j in range(1, n):
        manager[order[j]] = order[rng.int(0, j - 1)]
    has_reports = [False] * n
    for boss in manager:
        if boss != -1:
            has_reports[boss] = True
    inform = [rng.int(0, 1000) if has_reports[e] else 0 for e in range(n)]
    return {"n": n, "head_id": order[0], "manager": manager, "inform_time": inform}


def random_small_tree(rng):
    return _random_company(rng, rng.int(2, 30))


def random_medium_tree(rng):
    return _random_company(rng, rng.int(200, 2000))


def large_random_tree(rng):
    return _random_company(rng, N)


def deep_chain_random(rng):
    # One line of employees: each one reports to the one before, so the news has to go down every step.
    inform = [rng.int(0, 1000) for _ in range(N - 1)] + [0]
    return {"n": N, "head_id": 0, "manager": [-1] + list(range(N - 1)), "inform_time": inform}


def deep_chain_max(rng):
    # The same line with every wait at its largest value.
    return {"n": N, "head_id": 0, "manager": [-1] + list(range(N - 1)), "inform_time": [1000] * (N - 1) + [0]}
