"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz "


def random_message(rng):
    message = "".join(ALPHABET[rng.int(0, 26)] for _ in range(10000))
    return {"message": message, "limit": rng.int(20, 60)}


def one_piece(rng):
    letters = "abcdefghijklmnopqrstuvwxyz" * 385
    # 9,990 letters and a limit of 10,000: the whole message fits in one piece with its tag.
    return {"message": letters[:9990], "limit": 10000}


def ten_pieces(rng):
    # 137 letters with limit 20 need ten pieces: nine full pieces of 14 letters, then 11.
    return {"message": ("abcdefghijklmnopqrstuvwxyz" * 6)[:137], "limit": 20}


def too_tight(rng):
    # With a limit of 5 every tag already fills the piece, so nothing can be cut.
    return {"message": "x" * 10000, "limit": 5}
