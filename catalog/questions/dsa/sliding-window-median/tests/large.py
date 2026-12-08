"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 100_000
LOW, HIGH = -2_147_483_648, 2_147_483_647


def random_window(rng):
    # Full-range values in a window of 99,000: about a thousand medians, each a different middle.
    return {"nums": [rng.int(LOW, HIGH) for _ in range(N)], "k": 99_000}


def sawtooth(rng):
    # Values swing between the two limits, so each window's middle comes from far outside its own ends.
    nums = []
    for i in range(N):
        if i % 2 == 0:
            nums.append(HIGH - rng.int(0, 1000))
        else:
            nums.append(LOW + rng.int(0, 1000))
    return {"nums": nums, "k": 99_500}


def whole_row(rng):
    # One window covering the whole list: the single median of 100,000 full-range values.
    return {"nums": [rng.int(LOW, HIGH) for _ in range(N)], "k": N}
