"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _text(rng, alphabet, n):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n))


def random_letters(rng):
    # Random letters from the whole alphabet, at the length limit.
    return {"s": _text(rng, "abcdefghijklmnopqrstuvwxyz", N)}


def two_letters(rng):
    # Only two letters, so later places often match earlier ones and many turn shares are possible.
    return {"s": _text(rng, "ab", N)}


def mirrored(rng):
    # The second half reverses the first, so the string is a palindrome built from three letters.
    half = _text(rng, "abc", N // 2)
    return {"s": half + half[::-1]}
