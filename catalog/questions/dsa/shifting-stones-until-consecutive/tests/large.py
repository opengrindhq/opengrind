"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def spread_run(rng):
    # Stones at both limits, the rest scattered at random: all positions different.
    stones = [1, 10**9] + rng.sample(range(2, 10**9), 9998)
    rng.shuffle(stones)
    return {"stones": stones}


def block_stray(rng):
    # A solid block of 9,999 stones and one stone at the far limit.
    stones = list(range(1, 10000)) + [10**9]
    rng.shuffle(stones)
    return {"stones": stones}


def even_steps(rng):
    # Stones every 7 positions, already in order.
    return {"stones": [i * 7 for i in range(10000)]}
