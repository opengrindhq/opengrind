# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

LETTERS = 'abc'


def max_random(rng):
    # Five words of four letters each, chosen at random from a, b and c.
    return {'words': [''.join(LETTERS[rng.int(0, 2)] for _ in range(4)) for _ in range(5)]}


def max_mixed(rng):
    # Five words of random lengths from one to four.
    words = []
    for _ in range(5):
        length = rng.int(1, 4)
        words.append(''.join(LETTERS[rng.int(0, 2)] for _ in range(length)))
    return {'words': words}


def max_distinct(rng):
    # Five different words of the longest length, drawn from all 81 possibilities.
    pool = [a + b + c + d for a in LETTERS for b in LETTERS for c in LETTERS for d in LETTERS]
    return {'words': rng.sample(pool, 5)}
