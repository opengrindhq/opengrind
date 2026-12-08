"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 50


def _words(rng, count, length):
    return ["".join(chr(97 + rng.int(0, 25)) for _ in range(length)) for _ in range(count)]


def _times(rng):
    return sorted(rng.sample(range(0, 1_000_000_001), N))


def random_pool(rng):
    users = _words(rng, 8, 4)
    pages = _words(rng, 6, 3)
    return {
        "username": [users[rng.int(0, 7)] for _ in range(N)],
        "website": [pages[rng.int(0, 5)] for _ in range(N)],
        "timestamp": _times(rng),
    }


def one_user(rng):
    pages = _words(rng, 3, 2)
    return {
        "username": ["solo"] * N,
        "website": [pages[rng.int(0, 2)] for _ in range(N)],
        "timestamp": _times(rng),
    }


def two_users(rng):
    names = ["ann", "bo"]
    pages = _words(rng, 4, 5)
    return {
        "username": [names[rng.int(0, 1)] for _ in range(N)],
        "website": [pages[rng.int(0, 3)] for _ in range(N)],
        "timestamp": _times(rng),
    }


def all_same(rng):
    users = _words(rng, 5, 6)
    return {
        "username": [users[rng.int(0, 4)] for _ in range(N)],
        "website": ["home"] * N,
        "timestamp": _times(rng),
    }
