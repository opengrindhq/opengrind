"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def repeated_letter(rng):
    # Every position matches every start, so each start of the first piece is a candidate.
    return {"s": "a" * N, "p": "*" + "a" * 5_000 + "*"}


def random_letters(rng):
    def piece(low, high):
        return "".join("ab"[rng.int(0, 1)] for _ in range(rng.int(low, high)))

    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    p = piece(3, 6) + "*" + piece(2, 4) + "*" + piece(3, 6)
    return {"s": s, "p": p}


def long_pattern(rng):
    # A long first piece, then a middle piece that ends in the first b of the text. The shortest fit has to
    # start late enough for the long first piece to fit before the middle piece.
    s = "a" * (N - 10) + "b" * 10
    p = "a" * 40_000 + "*" + "a" * 1_000 + "b" + "*"
    return {"s": s, "p": p}
