"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "ABCDEFGHIJ"


def solvable_sum(rng):
    # A secret digit for each letter, then five six-digit words whose sum is spelled with the same letters.
    digits = list(range(10))
    rng.shuffle(digits)
    letter_of = {digits[i]: LETTERS[i] for i in range(10)}
    total = 0
    words = []
    for _ in range(5):
        digit_list = [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(5)]
        total += int("".join(str(d) for d in digit_list))
        words.append("".join(letter_of[d] for d in digit_list))
    return {"words": words, "result": "".join(letter_of[int(ch)] for ch in str(total))}


def unsolvable_random(rng):
    # Seven letters per word, drawn at random from ten letters: almost never solvable, and the search must prove it.
    words = ["".join(LETTERS[rng.int(0, 9)] for _ in range(7)) for _ in range(5)]
    result = "".join(LETTERS[rng.int(0, 9)] for _ in range(7))
    return {"words": words, "result": result}
