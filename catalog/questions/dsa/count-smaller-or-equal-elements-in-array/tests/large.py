# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    # Both arrays random over the full value range.
    a = [rng.int(-10**9, 10**9) for _ in range(N)]
    b = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"a": a, "b": b}


def sorted_row(rng):
    # a rises in steps across the range; b is spread out and shuffled so it is not in order.
    a = [i * 20_000 - 10**9 for i in range(N)]
    b = [i * 10_000 - 500_000_000 for i in range(N)]
    rng.shuffle(b)
    return {"a": a, "b": b}


def extremes_row(rng):
    # a alternates between the two limits; b is half at each limit, so answers are 100,000 and 50,000.
    a = [-10**9 if i % 2 else 10**9 for i in range(N)]
    b = [-10**9] * (N // 2) + [10**9] * (N - N // 2)
    return {"a": a, "b": b}
