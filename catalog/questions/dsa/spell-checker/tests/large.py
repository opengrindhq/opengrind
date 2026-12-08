# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected answers are computed by the build, never written here.

N = 100_000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_words(rng):
    seen = set()
    words = []
    while len(words) < N:
        length = rng.int(10, 20)
        word = ''.join(LETTERS[rng.int(0, 25)] for _ in range(length))
        if word not in seen:
            seen.add(word)
            words.append(word)
    base = words[rng.int(0, len(words) - 1)]
    last = 'a' if base[-1] != 'a' else 'b'
    return {'dictionary': words, 'query': base[:-1] + last}


def shared_prefix(rng):
    # Every word starts with the same twelve letters, so the shared prefix is long.
    stem = 'abcdefghijkl'
    seen = set()
    words = []
    while len(words) < N:
        tail = ''.join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(4, 8)))
        word = stem + tail
        if word not in seen:
            seen.add(word)
            words.append(word)
    return {'dictionary': words, 'query': stem + 'zz'}


def binary_words(rng):
    # Only two letters, so many words share long prefixes and the query may match a word by chance.
    seen = set()
    words = []
    while len(words) < N:
        word = ''.join('ab'[rng.int(0, 1)] for _ in range(rng.int(1, 20)))
        if word not in seen:
            seen.add(word)
            words.append(word)
    query = ''.join('ab'[rng.int(0, 1)] for _ in range(rng.int(1, 20)))
    return {'dictionary': words, 'query': query}
