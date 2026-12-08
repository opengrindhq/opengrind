"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def scattered_points(rng):
    # Each point has its own y, so no two points repeat; the x values spread over the whole range.
    return {"points": [[rng.int(0, 1_000_000_000), i] for i in range(N)], "w": rng.int(0, 20_000)}


def spaced_points(rng):
    # Neighbouring x values are 10,000 apart and w stays below that, so each point needs its own rectangle.
    return {"points": [[10_000 * i + 3, i] for i in range(N)], "w": rng.int(0, 9_999)}


def clustered_points(rng):
    # Many points share a narrow range of x values, so one rectangle covers many of them.
    return {"points": [[rng.int(0, 1_000), i] for i in range(N)], "w": rng.int(0, 50)}
