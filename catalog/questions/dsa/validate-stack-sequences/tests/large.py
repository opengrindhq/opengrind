"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def _distinct(rng):
    # N distinct values from 0 to 1000, in a random order.
    return rng.sample(list(range(0, 1001)), N)


def shuffled_pops(rng):
    # Removal order is a random shuffle of the pushed values, so it is almost never possible.
    pushed = _distinct(rng)
    popped = list(pushed)
    rng.shuffle(popped)
    return {"pushed": pushed, "popped": popped}


def random_valid(rng):
    # Build a real push and remove history at random, so the answer is true and the order looks random.
    pushed = _distinct(rng)
    popped = []
    held = []
    i = 0
    while len(popped) < N:
        if i < N and (not held or rng.int(0, 1) == 0):
            held.append(pushed[i])
            i += 1
        else:
            popped.append(held.pop())
    return {"pushed": pushed, "popped": popped}


def pushed_in_order(rng):
    # Every value is removed right after it is placed, so the removal order equals the placing order.
    pushed = list(range(0, N))
    return {"pushed": pushed, "popped": list(pushed)}
