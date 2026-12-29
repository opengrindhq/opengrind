"""Generators for the random and large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100000


def random_balanced(rng):
    n = 40
    k = rng.int(n // 3, 2 * n // 3)
    pos = list(range(n))
    rng.shuffle(pos)
    houses = [0] * n
    total = 0
    for p in pos[:k]:
        w = rng.int(3, 9)
        houses[p] = w
        total += w
    blacks = pos[k:]
    amounts = [1] * len(blacks)
    for _ in range(total - len(blacks)):
        amounts[rng.int(0, len(blacks) - 1)] += 1
    for p, a in zip(blacks, amounts):
        houses[p] = -a
    return {"houses": houses}


def max_balanced(rng):
    n = N
    k = rng.int(n // 3, 2 * n // 3)
    pos = list(range(n))
    rng.shuffle(pos)
    houses = [0] * n
    total = 0
    for p in pos[:k]:
        w = rng.int(3, 9)
        houses[p] = w
        total += w
    blacks = pos[k:]
    amounts = [1] * len(blacks)
    for _ in range(total - len(blacks)):
        amounts[rng.int(0, len(blacks) - 1)] += 1
    for p, a in zip(blacks, amounts):
        houses[p] = -a
    return {"houses": houses}


def max_alternating(rng):
    # White 10,000 and black 10,000 in turn: every gap is crossed by up to 10,000 units.
    return {"houses": [10000, -10000] * (N // 2)}


def max_wide(rng):
    # One full white house at one end, one full black house at the other: the widest possible move.
    return {"houses": [10000] + [0] * (N - 2) + [-10000]}


def max_halves(rng):
    # Every full white house, then every full black one: the largest possible cost, far past 32 bits.
    return {"houses": [10000] * (N // 2) + [-10000] * (N // 2)}
