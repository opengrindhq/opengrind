"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100


def random_word(rng):
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def singleton_word(rng):
    # Eleven letters appear nine times each and one more letter appears once. Removing that single
    # letter leaves every present letter at nine, so the answer is true.
    chosen = rng.sample(list(LETTERS), 12)
    letters = [c for c in chosen[:11] for _ in range(9)] + [chosen[11]]
    rng.shuffle(letters)
    return {"word": "".join(letters)}


def same_word(rng):
    # One letter repeated at the length limit.
    return {"word": "z" * N}
