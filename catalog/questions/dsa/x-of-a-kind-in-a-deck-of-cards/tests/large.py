"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_deck(rng):
    return {"deck": [rng.int(0, 9_999) for _ in range(N)]}


def four_piles(rng):
    # Four numbers with 2,500 cards each: the whole deck splits into groups of 2,500 (and smaller ones).
    deck = [v for v in (1000, 2000, 3000, 4000) for _ in range(2500)]
    rng.shuffle(deck)
    return {"deck": deck}


def one_odd_pile(rng):
    # Numbers 0 to 4997 with two cards each, then one number with three cards and one with a single card.
    deck = []
    for v in range(4998):
        deck += [v, v]
    deck += [4998, 4998, 4998, 4999]
    rng.shuffle(deck)
    return {"deck": deck}
