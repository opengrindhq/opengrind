# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.


def _place(rng, n, counts):
    # Pick distinct squares for all pieces at once, then split them into the four groups.
    cells = rng.sample(list(range(n * n)), sum(counts))
    groups = []
    start = 0
    for k in counts:
        groups.append([[cell // n, cell % n] for cell in cells[start:start + k]])
        start += k
    return groups


def random_mid(rng):
    n = rng.int(20, 60)
    counts = [rng.int(0, 15) for _ in range(4)]
    knights, rooks, bishops, queens = _place(rng, n, counts)
    return {"n": n, "knights": knights, "rooks": rooks, "bishops": bishops, "queens": queens}


def max_random(rng):
    # A full board with 950 pieces of mixed kinds, placed at random.
    counts = [rng.int(150, 250), rng.int(150, 250), rng.int(150, 250), rng.int(100, 200)]
    knights, rooks, bishops, queens = _place(rng, 1000, counts)
    return {"n": 1000, "knights": knights, "rooks": rooks, "bishops": bishops, "queens": queens}


def max_queens(rng):
    # 1000 queens at random squares of a 1000 by 1000 board: almost every square is attacked.
    knights, rooks, bishops, queens = _place(rng, 1000, [0, 0, 0, 1000])
    return {"n": 1000, "knights": knights, "rooks": rooks, "bishops": bishops, "queens": queens}


def max_empty(rng):
    # The largest board with no pieces: every square is safe.
    return {"n": 1000, "knights": [], "rooks": [], "bishops": [], "queens": []}
