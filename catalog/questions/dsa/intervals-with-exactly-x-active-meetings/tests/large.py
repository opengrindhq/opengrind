"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_meetings(rng):
    out = []
    for _ in range(N):
        s = rng.int(0, 999_000_000)
        out.append([s, s + rng.int(1, 1000)])
    return {"meetings": out, "x": rng.int(1, 5)}


def disjoint_meetings(rng):
    # Every meeting is separate, so each one is its own window at x = 1. Shuffled so the order is not sorted.
    out = [[i * 10_000, i * 10_000 + 5_000] for i in range(N)]
    rng.shuffle(out)
    return {"meetings": out, "x": 1}


def stacked_meetings(rng):
    # Meeting i starts at i and ends at 10^9 - i, so the count climbs to 100,000 and stays there for a long plateau.
    return {"meetings": [[i, 1_000_000_000 - i] for i in range(N)], "x": N}
