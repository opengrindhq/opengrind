"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

ROWS = 50_000
CALLS = 50_000  # the most gather and scatter calls a test may make


def _hall(rows, seats, pick):
    calls = ["ConcertHall"]
    inputs = [[rows, seats]]
    for _ in range(CALLS):
        name, k, max_row = pick()
        calls.append(name)
        inputs.append([k, max_row])
    return {"calls": calls, "inputs": inputs}


def mixed_hall(rng):
    def pick():
        name = "gather" if rng.int(0, 1) == 0 else "scatter"
        return name, rng.int(1, 1_000_000), rng.int(0, ROWS - 1)
    return _hall(ROWS, 1_000_000_000, pick)


def tiny_groups(rng):
    # Groups of 1 to 10 in a hall of narrow rows, so rows fill up and the answers change often.
    def pick():
        name = "gather" if rng.int(0, 1) == 0 else "scatter"
        return name, rng.int(1, 10), rng.int(0, ROWS - 1)
    return _hall(ROWS, 10, pick)


def scatter_heavy(rng):
    def pick():
        name = "scatter" if rng.int(0, 9) < 8 else "gather"
        return name, rng.int(100_000_000, 1_000_000_000), rng.int(0, ROWS - 1)
    return _hall(ROWS, 1_000_000_000, pick)
