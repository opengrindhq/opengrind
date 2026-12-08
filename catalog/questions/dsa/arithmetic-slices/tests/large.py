"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def walk_random(rng):
    # A random walk with steps of -2 to 2, kept inside the value limits, so long equal-gap runs appear.
    nums = [0]
    for _ in range(N - 1):
        step = rng.int(-2, 2)
        nxt = nums[-1] + step
        if nxt > 1000 or nxt < -1000:
            nxt = nums[-1] - step
        nums.append(nxt)
    return {"nums": nums}


def flat_line(rng):
    # Every value at the top limit: one long run, the largest answer possible.
    return {"nums": [1000] * N}
