"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

ALPHA = 'abcdefghijklmnopqrstuvwxyz'


def word(rng):
    length = rng.int(1, 8)
    return ''.join([ALPHA[rng.int(0, 25)] for _ in range(length)])


def random_authors(rng):
    # Up to 1000 authors, each with a random number of books from 0 to 26.
    return {'authors': [[word(rng)] + [word(rng) for _ in range(rng.int(0, 26))] for _ in range(1000)]}


def full_authors(rng):
    # Every author has the largest allowed number of books.
    return {'authors': [[word(rng)] + [word(rng) for _ in range(26)] for _ in range(1000)]}


def one_author_full(rng):
    # A single author with the largest allowed number of books.
    return {'authors': [[word(rng)] + [word(rng) for _ in range(26)]]}
