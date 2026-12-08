"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def long_words(rng):
    return {"words": ["a" * 1000] * 3 + ["b" * 1000] * 2 + ["c" * 1000]}


def random_counts(rng):
    # Twenty different counts, each word group gets its own spelling.
    counts = rng.sample(list(range(1, 60)), 20)
    words = []
    for i, c in enumerate(counts):
        word = "s" + str(i) + "x" * rng.int(0, 5)
        words += [word] * c
    rng.shuffle(words)
    return {"words": words}


def many_counts(rng):
    # Counts 1 to 44, all different, so the list holds 990 words.
    words = []
    for i in range(1, 45):
        words += ["w" + str(i)] * i
    rng.shuffle(words)
    return {"words": words}
