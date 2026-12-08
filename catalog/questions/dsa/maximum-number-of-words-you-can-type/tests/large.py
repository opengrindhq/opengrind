"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LIMIT = 10_000


def random_text(rng):
    # Words of 1 to 7 letters, added until the text reaches the length limit; three broken keys picked at random.
    words = []
    length = 0
    while True:
        size = rng.int(1, 7)
        extra = size + (1 if words else 0)
        if length + extra > LIMIT:
            break
        words.append("".join(LETTERS[rng.int(0, 25)] for _ in range(size)))
        length += extra
    broken = "".join(rng.sample(list(LETTERS), 3))
    return {"text": " ".join(words), "broken_letters": broken}


def single_letters(rng):
    # 5,000 one-letter words: 9,999 characters. Every letter except z is broken, so every word counts.
    text = " ".join("z" for _ in range(5000))
    return {"text": text, "broken_letters": LETTERS[:25]}
