"""Generators for the boards. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Every board made here has exactly one solution: blanks are removed from a full grid only while the
grid still has a single answer."""


def _full_grid(rng):
    # The standard pattern is a valid grid. Relabelling the digits and shuffling rows and columns
    # within their bands and stacks keeps it valid, and makes every grid different.
    digits = list(range(1, 10))
    rng.shuffle(digits)
    bands = [0, 1, 2]
    rng.shuffle(bands)
    rows = []
    for b in bands:
        inner = [0, 1, 2]
        rng.shuffle(inner)
        rows += [3 * b + i for i in inner]
    stacks = [0, 1, 2]
    rng.shuffle(stacks)
    cols = []
    for s in stacks:
        inner = [0, 1, 2]
        rng.shuffle(inner)
        cols += [3 * s + i for i in inner]
    grid = []
    for r in rows:
        grid.append([digits[(3 * (r % 3) + r // 3 + c) % 9] for c in cols])
    return grid


def _count(board, limit):
    # How many solutions the board has, counted up to limit. 0 marks a blank.
    rows, cols, boxes = [0] * 9, [0] * 9, [0] * 9
    blanks = []
    for r in range(9):
        for c in range(9):
            v = board[r][c]
            if v:
                bit = 1 << v
                rows[r] |= bit
                cols[c] |= bit
                boxes[3 * (r // 3) + c // 3] |= bit
            else:
                blanks.append((r, c))
    found = [0]

    def options(r, c):
        return 0x3FE & ~(rows[r] | cols[c] | boxes[3 * (r // 3) + c // 3])

    def search(left):
        if not left:
            found[0] += 1
            return
        best, fewest = 0, 10
        for i, (r, c) in enumerate(left):
            n = bin(options(r, c)).count("1")
            if n < fewest:
                best, fewest = i, n
        r, c = left[best]
        rest = left[:best] + left[best + 1:]
        mask = options(r, c)
        b = 3 * (r // 3) + c // 3
        for d in range(1, 10):
            bit = 1 << d
            if mask & bit:
                rows[r] |= bit
                cols[c] |= bit
                boxes[b] |= bit
                search(rest)
                rows[r] ^= bit
                cols[c] ^= bit
                boxes[b] ^= bit
                if found[0] >= limit:
                    return

    search(blanks)
    return found[0]


def _puzzle(rng, blanks):
    # Blank cells in random order, keeping each removal only while the board still has one answer.
    # With blanks=None it keeps going until no more cells can be blanked.
    board = _full_grid(rng)
    order = [(r, c) for r in range(9) for c in range(9)]
    rng.shuffle(order)
    removed = 0
    for r, c in order:
        if blanks is not None and removed >= blanks:
            break
        keep = board[r][c]
        board[r][c] = 0
        if _count(board, 2) == 1:
            removed += 1
        else:
            board[r][c] = keep
    return board


def _text(board):
    return [["." if v == 0 else str(v) for v in row] for row in board]


def full_board(rng):
    # Nothing is blank: the board is returned as it is.
    return {"board": _text(_full_grid(rng))}


def one_blank(rng):
    return {"board": _text(_puzzle(rng, 1))}


def few_blanks(rng):
    return {"board": _text(_puzzle(rng, 6))}


def typical(rng):
    return {"board": _text(_puzzle(rng, None))}
