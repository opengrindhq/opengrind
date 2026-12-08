"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def one_change(rng):
    # word2 is a subsequence of word1 with one letter changed, so an answer exists.
    word1 = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    picks = sorted(rng.sample(range(N), N // 2))
    letters = [word1[i] for i in picks]
    at = rng.int(0, len(letters) - 1)
    letters[at] = "b" if letters[at] == "a" else "a"
    return {"word1": word1, "word2": "".join(letters)}


def all_one_letter(rng):
    # word1 is all a's, and word2 ends in two letters that differ from a: two changes are needed, so no answer.
    return {"word1": "a" * N, "word2": "a" * (N // 2 - 2) + "bc"}


def random_letters(rng):
    word1 = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    word2 = "".join(chr(97 + rng.int(0, 25)) for _ in range(N // 2))
    return {"word1": word1, "word2": word2}
