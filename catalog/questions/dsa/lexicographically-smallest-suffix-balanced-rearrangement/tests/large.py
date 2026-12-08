"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def balanced_shuffle(rng):
    # Four letters with counts 8, 8, 7, 7: the balance is close, so many rearrangements are good.
    letters = ["a", "b", "c", "d"]
    pool = [letters[i % 4] for i in range(30)]
    rng.shuffle(pool)
    return {"s": "".join(pool), "k": rng.int(2, 4)}


def three_letters(rng):
    # Three letters with random counts that add up to 30.
    a = rng.int(5, 15)
    b = rng.int(5, 15)
    pool = ["x"] * a + ["y"] * b + ["z"] * (30 - a - b)
    rng.shuffle(pool)
    return {"s": "".join(pool), "k": rng.int(3, 12)}


def random_mix(rng):
    # Four letters drawn at random, with a gap anywhere from 0 to the limit.
    chars = "abcd"
    return {"s": "".join([chars[rng.int(0, 3)] for _ in range(30)]), "k": rng.int(0, 30)}
