"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_POSITION = 1_000_000_000


def random_moves(rng):
    # Distinct starting positions, and every group is moved exactly once, in random order. The groups land on
    # 2,000 random spots, so the answer stays a short list.
    seen = set()
    positions = []
    while len(positions) < N:
        value = rng.int(1, MAX_POSITION)
        if value not in seen:
            seen.add(value)
            positions.append(value)
    sources = list(positions)
    rng.shuffle(sources)
    spots = [rng.int(1, MAX_POSITION) for _ in range(2_000)]
    targets = [spots[rng.int(0, 1_999)] for _ in range(N)]
    return {"positions": positions, "sources": sources, "targets": targets}


def walk_chain(rng):
    # Each group moves one step along, onto the group that is already waiting there and then moves on too.
    return {
        "positions": list(range(1, N + 1)),
        "sources": list(range(1, N + 1)),
        "targets": list(range(2, N + 2)),
    }


def pile_up(rng):
    # Every group moves onto the same far position.
    return {
        "positions": list(range(1, N + 1)),
        "sources": list(range(1, N + 1)),
        "targets": [MAX_POSITION] * N,
    }
