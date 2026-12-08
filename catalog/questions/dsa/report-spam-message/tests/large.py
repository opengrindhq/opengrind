"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _word(rng, lo, hi):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(lo, hi)))


def no_hits_long(rng):
    # Every word is 15 letters long, and the two lists never share one: each message word is checked in full.
    return {
        "message": [_word(rng, 15, 15) for _ in range(N)],
        "banned_words": [_word(rng, 15, 15) for _ in range(N)],
    }


def one_hit_late(rng):
    # Random words, then two banned words are planted at the very end of the message.
    message = [_word(rng, 6, 15) for _ in range(N)]
    banned = [_word(rng, 6, 15) for _ in range(N)]
    message[-1] = banned[0]
    message[-2] = banned[1]
    return {"message": message, "banned_words": banned}


def pool_repeats(rng):
    # A small pool of words, used over and over: lots of repeats, and many hits.
    pool = [_word(rng, 3, 6) for _ in range(300)]
    message = [pool[rng.int(0, 299)] for _ in range(N)]
    banned = [pool[rng.int(0, 299)] for _ in range(50)]
    return {"message": message, "banned_words": banned}
