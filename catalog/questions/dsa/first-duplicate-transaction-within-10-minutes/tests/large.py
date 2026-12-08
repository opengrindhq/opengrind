"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_stream(rng):
    n = 100_000
    ids = [rng.int(1, 50_000) for _ in range(n)]
    times = []
    t = 0
    for _ in range(n):
        t += rng.int(0, 3)
        times.append(t)
    return {"ids": ids, "times": times}


def distinct_stream(rng):
    # 1000003 is prime and 7919 is not a multiple of it, so these IDs are all different.
    n = 100_000
    ids = [(i * 7919) % 1_000_003 + 1 for i in range(n)]
    times = [i * 10 for i in range(n)]
    return {"ids": ids, "times": times}


def late_repeat_stream(rng):
    # All IDs differ except the last one, which repeats the one before it 10 minutes later.
    n = 100_000
    ids = [(i * 7919) % 1_000_003 + 1 for i in range(n)]
    times = [i * 20 for i in range(n)]
    ids[-1] = ids[-2]
    times[-1] = times[-2] + 10
    return {"ids": ids, "times": times}
