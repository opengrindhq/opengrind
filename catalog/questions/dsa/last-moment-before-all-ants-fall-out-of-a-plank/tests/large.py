"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_split(rng):
    # Random positions on the plank, each one sent left or right by a coin flip.
    positions = list(range(N + 1))
    rng.shuffle(positions)
    count = rng.int(N // 2, N)
    left = []
    right = []
    for p in positions[:count]:
        if rng.int(0, 1) == 0:
            left.append(p)
        else:
            right.append(p)
    return {"n": N, "left": left, "right": right}


def all_left(rng):
    # Every position on the plank has an ant, and all of them walk left: the ant at n needs the whole plank.
    return {"n": N, "left": list(range(N + 1)), "right": []}


def split_halves(rng):
    # The left half walks left and the right half walks right, so the two far ants decide the answer.
    half = N // 2
    return {"n": N, "left": list(range(0, half)), "right": list(range(half, N + 1))}
