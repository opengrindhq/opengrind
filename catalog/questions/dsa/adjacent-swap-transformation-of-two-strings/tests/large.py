"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50


def random_pair(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    target = list(letters)
    rng.shuffle(target)
    return {"source": "".join(letters), "target": "".join(target)}


def reverse_alphabet(rng):
    s = ("abcdefghijklmnopqrstuvwxyz" * 2)[:N]
    return {"source": s, "target": s[::-1]}


def two_blocks(rng):
    return {"source": "z" * 25 + "y" * 25, "target": "y" * 25 + "z" * 25}
