"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

BOARD = 12
WORDS = 30_000
LOWER = "abcdefghijklmnopqrstuvwxyz"


def _board(rng, alphabet):
    return [[alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(BOARD)] for _ in range(BOARD)]


def _walk(rng, board, length):
    # The letters along a random path that never reuses a cell, or None if the walk gets stuck.
    r, c = rng.int(0, BOARD - 1), rng.int(0, BOARD - 1)
    path = [(r, c)]
    while len(path) < length:
        steps = [(nr, nc) for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1))
                 if 0 <= nr < BOARD and 0 <= nc < BOARD and (nr, nc) not in path]
        if not steps:
            return None
        r, c = steps[rng.int(0, len(steps) - 1)]
        path.append((r, c))
    return "".join(board[r][c] for r, c in path)


def _words_from_walks(rng, board, length):
    words = set()
    while len(words) < WORDS:
        word = _walk(rng, board, length())
        if word is not None:
            words.add(word)
    out = sorted(words)
    rng.shuffle(out)
    return out


def walked_words(rng):
    # Every word is spelled on the board, and lengths vary, so many words are found.
    board = _board(rng, "abcd")
    return {"board": board, "words": _words_from_walks(rng, board, lambda: rng.int(1, 10))}


def random_board(rng):
    # Random words over the whole alphabet on a random board: almost none are found, and each
    # word has to be searched for on its own.
    board = _board(rng, LOWER)
    words = set()
    while len(words) < WORDS:
        n = rng.int(1, 10)
        words.add("".join(LOWER[rng.int(0, 25)] for _ in range(n)))
    out = sorted(words)
    rng.shuffle(out)
    return {"board": board, "words": out}


def long_walks(rng):
    # Only words of the full length 10, all spelled on the board.
    board = _board(rng, "abcd")
    return {"board": board, "words": _words_from_walks(rng, board, lambda: 10)}
