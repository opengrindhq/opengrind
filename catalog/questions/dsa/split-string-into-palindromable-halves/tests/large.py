# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def large_random(rng):
    letters = []
    for _ in range(N):
        letters.append(chr(97 + rng.int(0, 25)))
    return {"s": "".join(letters)}


def large_five_odd(rng):
    # Six letters appear an odd number of times in the whole string, so no cut can work.
    return {"s": "a" * 99995 + "bcdef"}


def large_tail(rng):
    # A long run of one letter: the first cut already works.
    return {"s": "a" * 99999 + "b"}
