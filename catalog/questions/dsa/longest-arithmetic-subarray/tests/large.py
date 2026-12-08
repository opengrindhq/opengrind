# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def long_streaks(rng):
    # Streaks of random length and step, cut at the value limits, so long answers show up.
    nums = []
    while len(nums) < N:
        start = rng.int(-10_000, 10_000)
        step = rng.int(-3, 3)
        length = rng.int(2, 900)
        for k in range(length):
            nums.append(max(-10_000, min(10_000, start + step * k)))
    return {"nums": nums[:N]}


def extreme_steps(rng):
    # Values jump between the two limits, so steps alternate between 20,000 and -20,000 and no streak is longer than 2.
    return {"nums": [-10_000 if i % 2 == 0 else 10_000 for i in range(N)]}
