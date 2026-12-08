"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    enemies = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"enemy_energies": enemies, "current_energy": rng.int(0, 1_000_000_000)}


def all_max(rng):
    # Every enemy and the starting energy at the limit.
    return {"enemy_energies": [1_000_000_000] * N, "current_energy": 1_000_000_000}


def all_ones(rng):
    # The cheapest enemies with the most energy: the answer is about a billion.
    return {"enemy_energies": [1] * N, "current_energy": 1_000_000_000}
