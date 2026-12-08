"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def random_values(rng):
    return {"nums": [rng.int(0, 5000) for _ in range(N)]}


def alternating_big(rng):
    # Odd and even values take turns, starting with an odd one, so many values must change sides.
    nums = []
    for i in range(N):
        if i % 2 == 0:
            nums.append(2 * rng.int(0, 2499) + 1)
        else:
            nums.append(2 * rng.int(0, 2500))
    return {"nums": nums}


def limit_values(rng):
    # Only the two ends of the range, so there are many duplicates and the limits are in play.
    return {"nums": [5000 * rng.int(0, 1) for _ in range(N)]}
