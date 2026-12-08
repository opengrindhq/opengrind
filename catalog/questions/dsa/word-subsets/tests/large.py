"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_word(rng, low, high):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(low, high)))


def unique_words(rng, count, low, high):
    seen = set()
    out = []
    while len(out) < count:
        w = random_word(rng, low, high)
        if w not in seen:
            seen.add(w)
            out.append(w)
    return out


def many_complete(rng):
    # Ten thousand words of full length, and a short second list that about one word in thirty satisfies.
    return {"words1": unique_words(rng, 10_000, 10, 10), "words2": ["e", "a", "o"]}


def all_pass_heavy(rng):
    # Every second-list word asks for at most two a's and two b's, so many first-list words pass many of them.
    words2 = ["".join("ab"[rng.int(0, 1)] for _ in range(rng.int(1, 2))) for _ in range(10_000)]
    seen = set()
    words1 = []
    while len(words1) < 10_000:
        w = "".join("abcde"[rng.int(0, 4)] for _ in range(10))
        if w not in seen:
            seen.add(w)
            words1.append(w)
    return {"words1": words1, "words2": words2}


def none_complete(rng):
    # Ten thousand random words that ask for many copies of many letters: no first-list word can cover them all.
    return {"words1": unique_words(rng, 10_000, 1, 10), "words2": [random_word(rng, 1, 10) for _ in range(10_000)]}
