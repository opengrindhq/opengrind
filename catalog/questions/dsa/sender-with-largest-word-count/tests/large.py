"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHA = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"


def _letters(rng, count):
    return "".join(ALPHA[rng.int(0, 51)] for _ in range(count))


def _message(rng):
    # Words of 1 to 8 letters joined by single spaces, up to 100 characters in all.
    text = ""
    target = rng.int(1, 100)
    while len(text) < target:
        word = _letters(rng, rng.int(1, 8))
        candidate = word if not text else text + " " + word
        if len(candidate) > 100:
            break
        text = candidate
    return text


def random_chat(rng):
    names = [_letters(rng, rng.int(1, 10)) for _ in range(40)]
    messages = [_message(rng) for _ in range(10000)]
    senders = [names[rng.int(0, 39)] for _ in range(10000)]
    return {"messages": messages, "senders": senders}


def long_chat(rng):
    # Long messages of single-letter words, close to the 100-character limit, from ten-letter names.
    names = [_letters(rng, 10) for _ in range(5)]
    messages = [" ".join(["a"] * rng.int(1, 50)) for _ in range(10000)]
    senders = [names[rng.int(0, 4)] for _ in range(10000)]
    return {"messages": messages, "senders": senders}


def tie_chat(rng):
    # One hundred senders, each with exactly one hundred one-word messages, so every count ties.
    names = ["N" + chr(97 + i % 26) + chr(97 + i // 26) for i in range(100)]
    senders = [names[i % 100] for i in range(10000)]
    rng.shuffle(senders)
    return {"messages": ["hey"] * 10000, "senders": senders}
