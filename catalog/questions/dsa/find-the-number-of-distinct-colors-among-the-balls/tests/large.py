"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_queries(rng):
    # Balls and colors drawn from the whole range, so most balls are new and most colors differ.
    return {
        "limit": 1_000_000_000,
        "queries": [[rng.int(0, 1_000_000_000), rng.int(1, 1_000_000_000)] for _ in range(N)],
    }


def recolor_heavy(rng):
    # Only 500 balls and 50 colors, so most queries repaint a ball that already has a color.
    return {"limit": 500, "queries": [[rng.int(0, 500), rng.int(1, 50)] for _ in range(N)]}


def one_color(rng):
    # Every query paints a random ball the largest allowed color, so the count stays at one.
    return {"limit": 1_000_000_000, "queries": [[rng.int(0, 1_000_000_000), 1_000_000_000] for _ in range(N)]}
