"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    # 300 base words, each shuffled into a few thousand anagrams of itself.
    bases = []
    for _ in range(300):
        bases.append([LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 100))])
    words = []
    for _ in range(10_000):
        letters = bases[rng.int(0, 299)][:]
        rng.shuffle(letters)
        words.append("".join(letters))
    return {"strs": words}


def all_z(rng):
    return {"strs": ["z" * 100] * 10_000}


def two_groups(rng):
    # Two random words of 60 letters; every other word is a shuffle of one of them.
    first = [LETTERS[rng.int(0, 25)] for _ in range(60)]
    second = [LETTERS[rng.int(0, 25)] for _ in range(60)]
    words = []
    for i in range(10_000):
        letters = (first if i % 2 == 0 else second)[:]
        rng.shuffle(letters)
        words.append("".join(letters))
    return {"strs": words}
