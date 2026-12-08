"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, length):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(length))


def _pool(rng, size, max_length):
    return [_word(rng, rng.int(1, max_length)) for _ in range(size)]


def random_pool(rng):
    # Many videos per creator and many repeated ids, so totals and ties both matter.
    creators = _pool(rng, 300, 5)
    ids = _pool(rng, 2000, 5)
    return {
        "creators": [creators[rng.int(0, 299)] for _ in range(N)],
        "ids": [ids[rng.int(0, 1999)] for _ in range(N)],
        "views": [rng.int(0, 100_000) for _ in range(N)],
    }


def one_creator_max(rng):
    # One creator, every video at the top view count: the total is 10^10, past 32 bits, and every id ties.
    return {"creators": ["kay"] * N, "ids": ["vid"] * N, "views": [100_000] * N}


def random_singles(rng):
    # One-letter creators and five-letter ids, with views spread over the whole range.
    ids = _pool(rng, 500, 5)
    return {
        "creators": [LETTERS[rng.int(0, 25)] for _ in range(N)],
        "ids": [ids[rng.int(0, 499)] for _ in range(N)],
        "views": [rng.int(0, 100_000) for _ in range(N)],
    }
