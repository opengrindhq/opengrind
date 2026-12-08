"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

S_LEN = 1000
WORDS = 1000


def random_words(rng):
    # Random letters everywhere: most words cannot be made, and the longest made one is short.
    s = "".join(chr(ord("a") + rng.int(0, 25)) for _ in range(S_LEN))
    dictionary = ["".join(chr(ord("a") + rng.int(0, 25)) for _ in range(rng.int(1, 1000))) for _ in range(WORDS)]
    return {"s": s, "dictionary": dictionary}


def subsequence_words(rng):
    # Every word is made by keeping some letters of s, so most words pass and the longest one wins.
    s = "".join(chr(ord("a") + rng.int(0, 5)) for _ in range(S_LEN))
    dictionary = []
    for _ in range(WORDS):
        keep = sorted(rng.sample(range(S_LEN), rng.int(1, 1000)))
        dictionary.append("".join(s[i] for i in keep))
    return {"s": s, "dictionary": dictionary}


def one_letter_words(rng):
    # s is one letter repeated, so each word of that letter is made if it is no longer than s.
    s = "a" * S_LEN
    dictionary = ["a" * rng.int(1, 1000) for _ in range(WORDS)]
    return {"s": s, "dictionary": dictionary}
