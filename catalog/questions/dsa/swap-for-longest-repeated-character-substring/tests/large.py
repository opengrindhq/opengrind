"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def one_odd_letter(rng):
    # 19,999 q's and one r near the middle: the whole text becomes q's but one.
    return {"text": "q" * 9_999 + "r" + "q" * 10_000}


def three_letters(rng):
    return {"text": "".join(chr(97 + rng.int(0, 2)) for _ in range(N))}


def all_letters(rng):
    return {"text": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}
