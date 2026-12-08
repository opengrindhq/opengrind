"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# The table has N * N entries; N stays near 447 so the input stays near 200,000 numbers.
N = 447


def _table_of(word):
    # The table a word really has, built from the end of the word back to its start.
    n = len(word)
    table = [[0] * n for _ in range(n)]
    below = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        row = [0] * (n + 1)
        for j in range(n - 1, -1, -1):
            if word[i] == word[j]:
                row[j] = below[j + 1] + 1
        table[i] = row[:n]
        below = row
    return table


def random_letters(rng):
    return {"lcp": _table_of([rng.int(0, 25) for _ in range(N)])}


def two_letters(rng):
    return {"lcp": _table_of([rng.int(0, 1) for _ in range(N)])}


def one_letter(rng):
    return {"lcp": _table_of([0] * N)}


def alphabet_all(rng):
    n = 26
    return {"lcp": [[n - i if i == j else 0 for j in range(n)] for i in range(n)]}


def too_many_letters(rng):
    n = 27
    return {"lcp": [[n - i if i == j else 0 for j in range(n)] for i in range(n)]}
