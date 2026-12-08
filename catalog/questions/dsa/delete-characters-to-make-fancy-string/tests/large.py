"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 100_000


def small_alphabet(rng):
    # Only three letters, so runs of three turn up all through the string.
    return {"s": "".join(chr(97 + rng.int(0, 2)) for _ in range(LENGTH))}


def one_letter(rng):
    return {"s": "a" * LENGTH}


def triple_blocks(rng):
    # Each block has a run of three, and the blocks are too far apart to share a scan.
    return {"s": "qqqw" * (LENGTH // 4)}
