"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_eight(rng):
    balls = [rng.int(1, 6) for _ in range(8)]
    if sum(balls) % 2:
        # Changing one count by one flips the parity of the total, and stays within 1 to 6.
        balls[0] = balls[0] + 1 if balls[0] < 6 else balls[0] - 1
    return {"balls": balls}


def all_sixes(rng):
    return {"balls": [6] * 8}
