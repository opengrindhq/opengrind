"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_packs(rng):
    # 50 packs of 1 to 20 apples, and 50 boxes of 1 to 50 apples. The boxes hold more than the apples in practice.
    apple = [rng.int(1, 20) for _ in range(50)]
    capacity = [rng.int(1, 50) for _ in range(50)]
    return {"apple": apple, "capacity": capacity}


def full_boxes(rng):
    # 50 packs of 1 to 50 apples, and 50 boxes that each hold the most allowed: every box is the same size.
    apple = [rng.int(1, 50) for _ in range(50)]
    return {"apple": apple, "capacity": [50] * 50}
