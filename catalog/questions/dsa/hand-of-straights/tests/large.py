"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def groups_of_four(rng):
    # Runs of four consecutive numbers, shuffled together: a hand that can be split.
    hand = []
    for _ in range(N // 4):
        start = rng.int(0, 10**9 - 3)
        hand.extend([start, start + 1, start + 2, start + 3])
    rng.shuffle(hand)
    return {"hand": hand, "group_size": 4}


def scattered(rng):
    # Random numbers across the whole range: almost surely cannot be split.
    return {"hand": [rng.int(0, 10**9) for _ in range(N)], "group_size": 4}


def groups_of_2500(rng):
    # Four long runs that end at the top of the allowed range, shuffled together.
    hand = []
    for _ in range(4):
        start = rng.int(10**9 - 2505, 10**9 - 2500)
        hand.extend(range(start, start + 2500))
    rng.shuffle(hand)
    return {"hand": hand, "group_size": 2500}
