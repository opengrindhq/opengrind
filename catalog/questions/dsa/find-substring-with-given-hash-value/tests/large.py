"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"
N = 20000


def _text(rng, letters):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(N))


def _hash(text, power, modulo):
    total, weight = 0, 1
    for ch in text:
        total = (total + (ord(ch) - 96) * weight) % modulo
        weight = weight * power % modulo
    return total


def _case(rng, letters, k, power, modulo, start_low, start_high):
    # A window of the text is the target, so an answer exists. The start is picked from a range of positions.
    s = _text(rng, letters)
    start = rng.int(start_low, start_high)
    return {"s": s, "power": power, "modulo": modulo, "k": k, "hash_value": _hash(s[start:start + k], power, modulo)}


def big_window(rng):
    # The target window sits near the end, so a scan from the left has to pass nearly every window.
    k = 5000
    return _case(rng, ALPHABET, k, 31, 999999937, N - k - 200, N - k)


def few_letters(rng):
    return _case(rng, "abc", 1000, 31, 1000, 0, N - 1000)


def huge_base(rng):
    return _case(rng, ALPHABET, 2000, 1000000000, 1000000000, 0, N - 2000)
