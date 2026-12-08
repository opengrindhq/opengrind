"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

# Stored answers must stay short, and every row is output, so large tests stop at 15,000 cells.
CELLS = 15000


def random_size(rng):
    # A random height, then a random breadth that keeps height * breadth within the limit.
    height = rng.int(1, 1000)
    breadth = rng.int(1, CELLS // height)
    return {"height": height, "breadth": breadth}
