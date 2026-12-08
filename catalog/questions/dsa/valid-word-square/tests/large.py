"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 500


def random_square(rng):
    grid = [[""] * N for _ in range(N)]
    for i in range(N):
        for j in range(i, N):
            c = chr(97 + rng.int(0, 25))
            grid[i][j] = c
            grid[j][i] = c
    return {"words": ["".join(row) for row in grid]}


def near_square(rng):
    grid = [[""] * N for _ in range(N)]
    for i in range(N):
        for j in range(i, N):
            c = chr(97 + rng.int(0, 25))
            grid[i][j] = c
            grid[j][i] = c
    # Change one letter in the top-right corner so it no longer matches its partner.
    grid[0][N - 1] = chr(97 + (ord(grid[N - 1][0]) - 97 + 1) % 26)
    return {"words": ["".join(row) for row in grid]}


def full_square(rng):
    return {"words": ["z" * N for _ in range(N)]}


def tall_column(rng):
    return {"words": ["q" for _ in range(N)]}


def random_ragged(rng):
    words = []
    for _ in range(N):
        length = rng.int(1, N)
        words.append("".join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {"words": words}
