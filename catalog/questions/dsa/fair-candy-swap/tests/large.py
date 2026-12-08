"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOP = 100_000


def _shrink(values, excess):
    # Take `excess` candies off a list, spread over its boxes, keeping every box at least 1.
    n = len(values)
    while excess > 0:
        share = -(-excess // n)
        for idx in range(n):
            cut = min(values[idx] - 1, share, excess)
            values[idx] -= cut
            excess -= cut
            if excess == 0:
                break


def _lists_with_one_fair_trade(rng, na, nb):
    alice = [rng.int(1, TOP) for _ in range(na)]
    bob = [rng.int(1, TOP) for _ in range(nb)]
    # Shrink the lists until the totals differ by 2k, for a k that is not zero.
    k = rng.int(-500, 500) or 1
    gap = sum(alice) - sum(bob)
    target = 2 * k
    if gap > target:
        _shrink(alice, gap - target)
    elif gap < target:
        _shrink(bob, target - gap)
    # Now a trade of Alice's a for Bob's b is fair when a - b = k. Move one of Bob's boxes to that value.
    for _ in range(20_000):
        i = rng.int(0, na - 1)
        j = rng.int(0, nb - 1)
        b = 2 * (alice[i] - k) - bob[j]
        if 1 <= b <= TOP and b != alice[i]:
            bob[j] = b
            return {"alice_sizes": alice, "bob_sizes": bob}
    return {"alice_sizes": alice, "bob_sizes": bob}


def balanced_full(rng):
    return _lists_with_one_fair_trade(rng, 10_000, 10_000)


def uneven_lists(rng):
    return _lists_with_one_fair_trade(rng, 2_000, 9_000)
