"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _word(rng):
    length = rng.int(1, 20)
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def _words(rng, count):
    return [_word(rng) for _ in range(count)]


def _fit(words):
    # The longest run of whole words, from the start, that stays within 1000 letters.
    text = ""
    for word in words:
        if len(text) + len(word) > 1000:
            break
        text += word
    return text


def max_prefix_true(rng):
    words = _words(rng, 100)
    return {"s": _fit(words), "words": words}


def max_prefix_off(rng):
    # The same kind of list, but the last letter of the target is changed.
    words = _words(rng, 100)
    s = _fit(words)
    other = "a" if s[-1] != "a" else "b"
    return {"s": s[:-1] + other, "words": words}


def max_all_a(rng):
    return {"s": "a" * 100, "words": ["a"] * 100}


def random_text(rng):
    # A random target of 500 letters that no run of words is likely to spell.
    words = _words(rng, 30)
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(500))
    return {"s": s, "words": words}
