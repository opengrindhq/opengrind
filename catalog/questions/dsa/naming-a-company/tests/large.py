"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_ideas(rng):
    # Fifty thousand different words of random length, over the whole alphabet.
    seen = set()
    ideas = []
    while len(ideas) < N:
        length = rng.int(1, 10)
        word = "".join(chr(97 + rng.int(0, 25)) for _ in range(length))
        if word not in seen:
            seen.add(word)
            ideas.append(word)
    return {"ideas": ideas}


def four_letter_ideas(rng):
    # Different words over only four letters, so many swaps land close to existing words.
    seen = set()
    ideas = []
    while len(ideas) < N:
        length = rng.int(1, 10)
        word = "".join("abcd"[rng.int(0, 3)] for _ in range(length))
        if word not in seen:
            seen.add(word)
            ideas.append(word)
    return {"ideas": ideas}


def spread_ideas(rng):
    # The first letters cycle through the alphabet, and every tail is different, so no swap lands on a word.
    ideas = []
    for i in range(N):
        first = chr(97 + i % 26)
        tail = ""
        k = i
        for _ in range(5):
            tail = chr(97 + k % 26) + tail
            k //= 26
        ideas.append(first + tail)
    return {"ideas": ideas}
