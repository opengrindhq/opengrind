"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_ascending(rng):
    # Thirty distinct numbers in order, each after a random word: a long sentence of 60 tokens.
    numbers = sorted(rng.sample(list(range(1, 100)), 30))
    tokens = []
    for number in numbers:
        tokens.append(chr(97 + rng.int(0, 25)))
        tokens.append(str(number))
    return {"s": " ".join(tokens)}


def large_one_dip(rng):
    # The same kind of sentence, with one neighbouring pair swapped so that exactly one drop is hidden in it.
    numbers = sorted(rng.sample(list(range(1, 100)), 30))
    i = rng.int(0, 28)
    numbers[i], numbers[i + 1] = numbers[i + 1], numbers[i]
    tokens = []
    for number in numbers:
        tokens.append(chr(97 + rng.int(0, 25)))
        tokens.append(str(number))
    return {"s": " ".join(tokens)}


def large_random(rng):
    # Thirty random numbers in no particular order.
    numbers = [rng.int(1, 99) for _ in range(30)]
    tokens = []
    for number in numbers:
        tokens.append(chr(97 + rng.int(0, 25)))
        tokens.append(str(number))
    return {"s": " ".join(tokens)}
