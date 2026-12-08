"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N_LANGS = 500
USERS = 500
_ALL_PAIRS = [[u, v] for u in range(1, USERS + 1) for v in range(u + 1, USERS + 1)]


def random_crowd(rng):
    # Each user knows one to three languages picked at random, and 500 random friendships.
    languages = [rng.sample(range(1, N_LANGS + 1), rng.int(1, 3)) for _ in range(USERS)]
    return {"n": N_LANGS, "languages": languages, "friendships": rng.sample(_ALL_PAIRS, 500)}


def many_speakers(rng):
    # Each user knows between 5 and 40 languages, so most friends share one, but some pairs do not.
    languages = [rng.sample(range(1, N_LANGS + 1), rng.int(5, 40)) for _ in range(USERS)]
    return {"n": N_LANGS, "languages": languages, "friendships": rng.sample(_ALL_PAIRS, 500)}


def one_star(rng):
    # User 1 is friends with everyone else, and each user knows a single language.
    languages = [[rng.int(1, N_LANGS)] for _ in range(USERS)]
    friendships = [[1, v] for v in range(2, USERS + 1)]
    return {"n": N_LANGS, "languages": languages, "friendships": friendships}
