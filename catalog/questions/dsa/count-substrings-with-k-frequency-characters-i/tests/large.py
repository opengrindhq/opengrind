"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 3000


def small_alphabet(rng):
    # Only three letters, so some letter repeats often and the valid substrings start early.
    return {"s": "".join(chr(97 + rng.int(0, 2)) for _ in range(N)), "k": 40}


def one_letter(rng):
    # One letter throughout: every substring has the same letter, so k = 1 makes every substring count.
    return {"s": "a" * N, "k": 1}


def alphabet_cycle(rng):
    # The alphabet repeated: a letter first repeats after 26 steps.
    return {"s": "".join(chr(97 + i % 26) for i in range(N)), "k": 2}
