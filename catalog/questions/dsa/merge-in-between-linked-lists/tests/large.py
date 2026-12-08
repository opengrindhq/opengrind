"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_gap(rng):
    list1 = [rng.int(-1000, 1000) for _ in range(N)]
    list2 = [rng.int(-1000, 1000) for _ in range(N)]
    a = rng.int(1, N - 2)
    b = rng.int(a, N - 2)
    return {"list1": list1, "a": a, "b": b, "list2": list2}


def limit_values(rng):
    list1 = [rng.int(-2147483648, 2147483647) for _ in range(N)]
    list2 = [rng.int(-2147483648, 2147483647) for _ in range(N)]
    return {"list1": list1, "a": 1, "b": N - 2, "list2": list2}
