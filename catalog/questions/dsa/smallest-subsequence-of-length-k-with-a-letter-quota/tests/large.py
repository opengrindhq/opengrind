"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_text(rng):
    # Random lowercase text, with a letter and a quota picked at random.
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    letter = chr(97 + rng.int(0, 25))
    count = s.count(letter)
    return {"s": s, "k": rng.int(N // 2, N), "letter": letter, "repetition": min(count, rng.int(1, 300))}


def letter_heavy(rng):
    # Only two letters. Most of the string is b, and the quota takes most of the answer.
    s = "".join(chr(97 + rng.int(0, 1)) for _ in range(N))
    return {"s": s, "k": 30000, "letter": "b", "repetition": 20000}


def rare_letter(rng):
    # Exactly 400 copies of a, scattered among other letters: every copy must be kept.
    s = [chr(98 + rng.int(0, 24)) for _ in range(N)]
    for p in rng.sample(range(N), 400):
        s[p] = "a"
    return {"s": "".join(s), "k": 25000, "letter": "a", "repetition": 400}
