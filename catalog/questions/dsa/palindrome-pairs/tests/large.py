"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_words(rng):
    # 5,000 distinct words of 1 to 30 letters over a and b.
    seen = {}
    words = []
    while len(words) < 5000:
        n = rng.int(1, 30)
        w = "".join("ab"[rng.int(0, 1)] for _ in range(n))
        if w not in seen:
            seen[w] = True
            words.append(w)
    return {"words": words}


def palindromic_halves(rng):
    # Each word is a half followed by its reverse, so every word is a palindrome.
    seen = {}
    words = []
    while len(words) < 5000:
        n = rng.int(1, 12)
        half = "".join("abc"[rng.int(0, 2)] for _ in range(n))
        w = half + half[::-1]
        if w not in seen:
            seen[w] = True
            words.append(w)
    return {"words": words}


def long_pair(rng):
    # Two words of 300 letters: one x-run ending in y, and its mirror image.
    return {"words": ["x" * 299 + "y", "y" + "x" * 299]}


def long_mirrors(rng):
    # 20 random words of 300 letters, each given together with its reverse.
    seen = {}
    words = []
    while len(words) < 40:
        w = "".join("xyz"[rng.int(0, 2)] for _ in range(300))
        for x in (w, w[::-1]):
            if x not in seen and len(words) < 40:
                seen[x] = True
                words.append(x)
    return {"words": words}
