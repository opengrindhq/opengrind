"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

# Text and pattern run up to the limit of 10^5 characters.
LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100000


def text_of(rng, n):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(n))


def random_medium(rng):
    n = rng.int(20, 300)
    s = text_of(rng, n)
    keep = sorted(rng.sample(range(n), rng.int(1, n // 2)))
    removable = rng.sample(range(n), rng.int(0, n - 1))
    return {"s": s, "p": "".join(s[i] for i in keep), "removable": removable}


def random_large(rng):
    s = text_of(rng, N)
    keep = sorted(rng.sample(range(N), rng.int(1000, 40000)))
    removable = rng.sample(range(N), rng.int(0, N - 1))
    return {"s": s, "p": "".join(s[i] for i in keep), "removable": removable}


def all_removable(rng):
    # Only characters outside the pattern are listed, so every listed index can go: the answer is the list's length.
    s = text_of(rng, N)
    keep = set(rng.sample(range(N), 60000))
    removable = [i for i in range(N) if i not in keep]
    rng.shuffle(removable)
    return {"s": s, "p": "".join(s[i] for i in sorted(keep)), "removable": removable}


def pattern_is_text(rng):
    # The pattern is the whole text, so removing anything breaks it: the answer is 0.
    s = text_of(rng, N)
    return {"s": s, "p": s, "removable": rng.sample(range(N), 50000)}
