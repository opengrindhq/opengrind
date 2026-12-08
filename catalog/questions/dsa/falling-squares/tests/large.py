"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_small_grid(rng):
    # A small patch of the line with small squares, so stacks form often.
    return {"positions": [[rng.int(1, 50), rng.int(1, 10)] for _ in range(40)]}


def random_wide(rng):
    # Random positions and sides across the full ranges at the count limit.
    return {"positions": [[rng.int(1, 100_000_000), rng.int(1, 1_000_000)] for _ in range(N)]}


def crowded(rng):
    # Many squares packed into a short stretch, so most drops land on earlier ones.
    return {"positions": [[rng.int(1, 200), rng.int(1, 1000)] for _ in range(N)]}


def same_left(rng):
    # Every square dropped on the same spot at the largest coordinate and side.
    return {"positions": [[100_000_000, 1_000_000] for _ in range(N)]}


def spaced_out(rng):
    # Squares spaced 100,000 apart, each no wider than the gap, so none rest on another.
    return {"positions": [[1 + i * 100_000, rng.int(1, 100_000)] for i in range(N)]}
