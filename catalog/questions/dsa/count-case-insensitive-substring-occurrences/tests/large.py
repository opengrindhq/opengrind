"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_text(rng):
    chars = "aAbBcC"
    parent = "".join(chars[rng.int(0, 5)] for _ in range(N))
    return {"parent": parent, "sub": "aBc"}


def repeats(rng):
    # Every window matches, so the answer is near the maximum and the matches overlap heavily.
    parent = "".join("Aa"[i % 2] for i in range(N))
    return {"parent": parent, "sub": "aA" * 50}


def none_match(rng):
    # The substring never appears: the scan must still check every window.
    parent = "".join("xyz"[i % 3] for i in range(N))
    return {"parent": parent, "sub": "Q" * 100}
