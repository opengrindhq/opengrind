"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _piles(rng, n, low, high):
    # The total must be odd, so if the random total is even, nudge the first pile by one.
    piles = [rng.int(low, high) for _ in range(n)]
    if sum(piles) % 2 == 0:
        piles[0] = piles[0] + 1 if piles[0] < high else piles[0] - 1
    return piles


def random_piles(rng):
    return {"piles": _piles(rng, 2 * rng.int(1, 250), 1, 500)}


def random_full_row(rng):
    return {"piles": _piles(rng, 500, 1, 500)}


def small_values_row(rng):
    return {"piles": _piles(rng, 500, 1, 3)}


def heavy_row(rng):
    # Every pile at the top value except the last, which is one short, so the total is odd.
    return {"piles": [500] * 499 + [499]}
