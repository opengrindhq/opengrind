"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
PIECE = 200


def shuffled_pieces(rng):
    # Cut a random string into 1,000 pieces of 200 letters, then reorder them: the answer is yes.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    pieces = [s[i:i + PIECE] for i in range(0, N, PIECE)]
    rng.shuffle(pieces)
    return {"s": s, "t": "".join(pieces), "k": N // PIECE}


def one_piece_changed(rng):
    # The same shape, but two letters inside one piece swap places. The letters still match, but the pieces
    # no longer do, so the answer is no.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    pieces = [s[i:i + PIECE] for i in range(0, N, PIECE)]
    rng.shuffle(pieces)
    index = rng.int(0, len(pieces) - 1)
    piece = list(pieces[index])
    j = 1
    while piece[j] == piece[0]:
        j += 1
    piece[0], piece[j] = piece[j], piece[0]
    pieces[index] = "".join(piece)
    return {"s": s, "t": "".join(pieces), "k": N // PIECE}
