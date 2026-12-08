"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PIECES = ["G", "()", "(al)"]


def _command(rng, target):
    # Add random pieces until the command reaches the target length, never going past the limit of 100.
    s = ""
    while len(s) < target:
        piece = PIECES[rng.int(0, 2)]
        if len(s) + len(piece) <= 100:
            s += piece
    return s


def empty_pairs(rng):
    # Fifty empty pairs back to back: 100 characters, the longest command the limits allow.
    return {"command": "()" * 50}


def al_pairs(rng):
    # Twenty-five (al) pieces back to back: again exactly 100 characters.
    return {"command": "(al)" * 25}


def all_g(rng):
    # One hundred G pieces, the longest command made of the plain letter.
    return {"command": "G" * 100}


def random_command(rng):
    # A random mix of all three pieces, long enough to stress the scan.
    return {"command": _command(rng, rng.int(60, 100))}


def random_short(rng):
    # A short random mix, where each piece is easy to follow by eye.
    return {"command": _command(rng, rng.int(1, 12))}
