"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_clips(rng):
    clips = []
    for _ in range(N):
        start = rng.int(0, 100)
        clips.append([start, rng.int(start, 100)])
    return {"clips": clips, "time": rng.int(1, 100)}


def wide_random(rng):
    # Long clips from the first half of the event to the second half, so many of them overlap.
    clips = []
    for _ in range(N):
        clips.append([rng.int(0, 50), rng.int(50, 100)])
    return {"clips": clips, "time": 100}


def unit_clips(rng):
    # One-second clips laid end to end: every one of them is needed.
    return {"clips": [[i, i + 1] for i in range(N)], "time": 100}
