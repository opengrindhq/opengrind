"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

NAMES = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]


def _scrambled(rng, digits):
    chars = list("".join(NAMES[d] for d in digits))
    rng.shuffle(chars)
    return {"s": "".join(chars)}


def eights(rng):
    # 20,000 words of five letters: the longest string the limits allow.
    return _scrambled(rng, [8] * 20000)


def random_digits(rng):
    return _scrambled(rng, [rng.int(0, 9) for _ in range(20000)])


def nine_two_pairs(rng):
    # Nine and two share the letters n, i and e. Mixing them is where a greedy pass goes wrong.
    return _scrambled(rng, [9, 2] * 10000)
