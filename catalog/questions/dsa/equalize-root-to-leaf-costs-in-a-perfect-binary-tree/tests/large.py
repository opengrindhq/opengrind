"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_31(rng):
    # 31 nodes: a small tree with random costs.
    return {"n": 31, "cost": [rng.int(1, 10_000) for _ in range(31)]}


def random_255(rng):
    return {"n": 255, "cost": [rng.int(1, 10_000) for _ in range(255)]}


def random_max(rng):
    # The largest tree the limits allow (65,535 nodes is the biggest n with n + 1 a power of 2 under 10^5).
    n = 65_535
    return {"n": n, "cost": [rng.int(1, 10_000) for _ in range(n)]}


def ramp_max(rng):
    # Costs climb steadily with the node number, so the two sides of each node differ a little everywhere.
    n = 65_535
    return {"n": n, "cost": [1 + i * 10_000 // n for i in range(n)]}


def leaves_heavy(rng):
    # Every leaf costs the same and every inner node costs the same: already balanced, so the answer is 0.
    n = 32_767
    inner = n // 2
    return {"n": n, "cost": [1 if i + 1 <= inner else 10_000 for i in range(n)]}
