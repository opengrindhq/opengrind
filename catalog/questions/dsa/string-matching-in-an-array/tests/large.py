"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_words(rng):
    # Short random words over ten letters: many of them end up inside longer ones.
    letters = "abcdefghij"
    words = []
    while len(words) < N:
        w = "".join(letters[rng.int(0, 9)] for _ in range(rng.int(1, 30)))
        if w not in words:
            words.append(w)
    return {"words": words}


def fixed_length_words(rng):
    # 100 distinct words of length 30 can't sit inside one another, so the answer is empty.
    words = []
    for i in range(N):
        words.append("".join("b" if (i >> k) & 1 else "a" for k in range(30)))
    rng.shuffle(words)
    return {"words": words}


def letter_runs(rng):
    # Runs of one letter at every length from 1 to 30, for three letters: the long runs host the short ones.
    words = []
    for ch in "abc":
        for k in range(1, 31):
            words.append(ch * k)
    rng.shuffle(words)
    return {"words": words + ["ababababab", "cbcbcbcb", "bca"]}
