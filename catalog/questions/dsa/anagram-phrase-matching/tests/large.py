# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
N = 100000


def random_row(rng):
    # Words of 1 to 10 letters from a three-letter alphabet, so many words are anagrams of each other.
    letters = 'abc'
    words = []
    for _ in range(N):
        length = rng.int(1, 10)
        words.append(''.join(letters[rng.int(0, 2)] for _ in range(length)))
    phrases = []
    for _ in range(10000):
        size = rng.int(1, 10)
        phrases.append([words[rng.int(0, N - 1)] for _ in range(size)])
    return {'words': words, 'phrases': phrases}


def all_same(rng):
    # Every word is the same, so each phrase word has 100,000 choices and the product must be taken modulo.
    return {'words': ['z'] * N, 'phrases': [['z'] * 10 for _ in range(10000)]}


def permuted_row(rng):
    # Every word is a shuffle of the same ten letters, so every phrase word matches all 100,000 entries.
    base = list('abcdefghij')
    words = []
    for _ in range(N):
        letters = list(base)
        rng.shuffle(letters)
        words.append(''.join(letters))
    phrases = []
    for _ in range(10000):
        phrase = []
        for _ in range(10):
            letters = list(base)
            rng.shuffle(letters)
            phrase.append(''.join(letters))
        phrases.append(phrase)
    return {'words': words, 'phrases': phrases}
