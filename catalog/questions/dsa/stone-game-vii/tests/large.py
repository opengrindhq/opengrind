"""Generators for the large and medium tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_medium(rng):
    return {"stones": [rng.int(1, 1000) for _ in range(300)]}


def random_stones(rng):
    # Random values across the full range at the length limit.
    return {"stones": [rng.int(1, 1000) for _ in range(N)]}


def all_maximum(rng):
    # Every stone at the value limit.
    return {"stones": [1000] * N}


def zigzag_big(rng):
    # Big and tiny stones alternating, shuffled so no pattern is left to exploit.
    stones = [1000 if i % 2 == 0 else 1 for i in range(N)]
    rng.shuffle(stones)
    return {"stones": stones}
