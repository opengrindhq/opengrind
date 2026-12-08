"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Strings are at the constraint limit: 5 * 10^4 lowercase letters."""

N = 50_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def one_letter(rng):
    # The whole string is already a palindrome, so nothing is added.
    return {"s": "a" * N}


def mirrored_halves(rng):
    # A random half followed by its reverse: the whole string is a palindrome of even length.
    half = "".join(LETTERS[rng.int(0, 25)] for _ in range(N // 2))
    return {"s": half + half[::-1]}


def alternating(rng):
    # "abab...": the longest palindromic stretch from the front is everything except the last letter.
    return {"s": "ab" * (N // 2)}


def one_off_middle(rng):
    # A run of a's with one b at the middle: each long prefix is compared from both ends for a long stretch before it fails.
    half = N // 2
    return {"s": "a" * half + "b" + "a" * (N - half - 1)}
