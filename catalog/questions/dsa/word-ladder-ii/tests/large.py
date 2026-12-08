"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 5
LIMIT = 500
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def dense_ladder(rng):
    # Five-letter words built from four letters: about half of them are on the list, so each word has
    # many one-letter neighbours and the number of routes grows fast.
    pool = [a + b + c + d + e for a in "abcd" for b in "abcd" for c in "abcd" for d in "abcd" for e in "abcd"]
    pool.remove("aaaaa")
    pool.remove("dddda")
    rng.shuffle(pool)
    words = pool[: LIMIT - 1] + ["dddda"]
    rng.shuffle(words)
    return {"begin_word": "aaaaa", "end_word": "dddda", "word_list": words}


def scattered_ladder(rng):
    # Random five-letter words with one planted ladder of five steps from the begin word to the end word.
    start = [LETTERS[rng.int(0, 25)] for _ in range(LENGTH)]
    goal = [LETTERS[(LETTERS.index(c) + rng.int(1, 25)) % 26] for c in start]
    begin = "".join(start)
    chain = ["".join(goal[:k] + start[k:]) for k in range(1, LENGTH + 1)]
    words = list(chain)
    seen = set(chain)
    seen.add(begin)
    while len(words) < LIMIT:
        candidate = "".join(LETTERS[rng.int(0, 25)] for _ in range(LENGTH))
        if candidate not in seen:
            seen.add(candidate)
            words.append(candidate)
    rng.shuffle(words)
    return {"begin_word": begin, "end_word": chain[-1], "word_list": words}
