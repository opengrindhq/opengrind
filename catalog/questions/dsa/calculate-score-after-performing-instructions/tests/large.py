"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_program(rng):
    instructions = ["add" if rng.int(0, 1) == 0 else "jump" for _ in range(N)]
    values = [rng.int(-1000, 1000) for _ in range(N)]
    return {"instructions": instructions, "values": values}


def all_adds(rng):
    # Every step adds the largest allowed value, so the score reaches the top of its range.
    return {"instructions": ["add"] * N, "values": [1000] * N}


def all_jumps(rng):
    # Every index jumps one step forward, so the run walks off the end.
    return {"instructions": ["jump"] * N, "values": [1] * N}
