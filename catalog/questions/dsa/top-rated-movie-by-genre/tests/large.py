# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Titles are random letters and digits, 1 to 12 characters, and lists are at the size limit.


def random_list(rng):
    chars = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
    titles = []
    ratings = []
    for _ in range(100000):
        length = rng.int(1, 12)
        titles.append(''.join(chars[rng.int(0, 61)] for _ in range(length)))
        ratings.append(rng.int(0, 100))
    return {'titles': titles, 'ratings': ratings}


def all_zero(rng):
    chars = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
    titles = []
    for _ in range(100000):
        length = rng.int(1, 12)
        titles.append(''.join(chars[rng.int(0, 61)] for _ in range(length)))
    return {'titles': titles, 'ratings': [0] * 100000}


def tie_heavy(rng):
    # Ratings only 98 to 100, so the top rating is shared by many movies.
    chars = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
    titles = []
    ratings = []
    for _ in range(100000):
        length = rng.int(1, 12)
        titles.append(''.join(chars[rng.int(0, 61)] for _ in range(length)))
        ratings.append(rng.int(98, 100))
    return {'titles': titles, 'ratings': ratings}
