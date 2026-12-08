"""Generators for the tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns the
arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 100_000


def _letters(rng, n):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(n))


def _costs(rng, high):
    return [rng.int(0, high) for _ in range(26)]


def shift_same_letter(rng):
    return {"s": "m", "t": "m", "next_cost": [3] * 26, "previous_cost": [5] * 26}


def shift_single_step(rng):
    return {"s": "a", "t": "b", "next_cost": [1] * 26, "previous_cost": [1] * 26}


def shift_equal_costs(rng):
    # Every cost is the same, so the cheapest way is always the shortest way round.
    return {"s": _letters(rng, 50), "t": _letters(rng, 50), "next_cost": [7] * 26, "previous_cost": [7] * 26}


def shift_long_way_cheaper(rng):
    # Forward is a single step but costs 100; going back takes 25 steps and costs nothing.
    return {"s": "a", "t": "b", "next_cost": [100] + [0] * 25, "previous_cost": [0] * 26}


def shift_repeated(rng):
    # The same pair of letters over and over, so every position has the same answer.
    return {"s": "b" * 6, "t": "d" * 6, "next_cost": [1] * 26, "previous_cost": [1] * 26}


def shift_forward_free(rng):
    # Forward shifts cost nothing, and the target is five steps ahead.
    return {"s": "x", "t": "c", "next_cost": [0] * 26, "previous_cost": [1] * 26}


def shift_wrap(rng):
    # Forward from z wraps to a in one step, which is cheaper than going back 25 steps at a higher price.
    return {"s": "z", "t": "a", "next_cost": [1] * 26, "previous_cost": [4] * 26}


def shift_random_small(rng):
    n = rng.int(1, 12)
    return {"s": _letters(rng, n), "t": _letters(rng, n), "next_cost": _costs(rng, 9), "previous_cost": _costs(rng, 9)}


def shift_random_large(rng):
    # The longest strings with costs up to the limit, so the answer runs into the trillions.
    return {"s": _letters(rng, LENGTH), "t": _letters(rng, LENGTH), "next_cost": _costs(rng, 10**9),
            "previous_cost": _costs(rng, 10**9)}


def shift_far_apart(rng):
    # Every letter must cross the far side of the alphabet, with every cost at the limit: totals pass 32 bits.
    return {"s": "a" * LENGTH, "t": "n" * LENGTH, "next_cost": [10**9] * 26, "previous_cost": [10**9] * 26}
