"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

CHARS = "([{)]}X"


def random_brackets(rng):
    # Twenty characters from all six brackets and the wildcard, at the length limit.
    return {"s": "".join(CHARS[rng.int(0, 6)] for _ in range(20))}


def all_wild(rng):
    # Every character is a wildcard: the answer is True, and brute force has 6 to the 20th fills.
    return {"s": "X" * 20}


def mask_of_pairs(rng):
    # Ten bracket pairs in a row, each pair of one random kind; about a third of the characters become wildcards.
    out = []
    for _ in range(10):
        k = rng.int(0, 2)
        out.append("([{"[k])
        out.append(")]}"[k])
    return {"s": "".join("X" if rng.int(0, 2) == 0 else c for c in out)}
