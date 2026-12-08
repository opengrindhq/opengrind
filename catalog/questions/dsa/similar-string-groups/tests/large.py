"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 300  # words
LENGTH = 300  # letters in each word
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _base(rng):
    return [LETTERS[rng.int(0, 25)] for _ in range(LENGTH)]


def _one_swap(rng, letters):
    # A copy of the letters with two different positions swapped.
    word = letters[:]
    i = rng.int(0, LENGTH - 1)
    j = (i + rng.int(1, LENGTH - 1)) % LENGTH
    word[i], word[j] = word[j], word[i]
    return "".join(word)


def near_base(rng):
    # Every word is one swap away from the same base, so many pairs are friends and form long chains.
    base = _base(rng)
    return {"strs": [_one_swap(rng, base) for _ in range(N)]}


def random_perm(rng):
    # Independent shuffles of the same letters: almost no two words are friends.
    base = _base(rng)
    words = []
    for _ in range(N):
        word = base[:]
        rng.shuffle(word)
        words.append("".join(word))
    return {"strs": words}


def two_clusters(rng):
    # Two anagram bases, each with words one swap away: two clusters that never meet.
    first = _base(rng)
    second = first[:]
    rng.shuffle(second)
    words = [_one_swap(rng, first) for _ in range(N // 2)] + [_one_swap(rng, second) for _ in range(N // 2)]
    return {"strs": words}
