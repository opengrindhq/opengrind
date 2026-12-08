"""Generators for the large tests, at the constraint limit of 10^5 characters. Each takes the harness's seeded `rng`
and returns the arguments by name. The expected answers are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) == 1 else "0" for _ in range(N))}


def random_blocks(rng):
    # Long runs that alternate between 0s and 1s, so the best edge is somewhere in the middle of the string.
    pieces = []
    total = 0
    digit = "0"
    while total < N:
        run = rng.int(1, 3_000)
        pieces.append(digit * run)
        total += run
        digit = "1" if digit == "0" else "0"
    return {"s": "".join(pieces)[:N]}


def alternating(rng):
    # 1010... at the full length: the answer is half the length, and many edge positions tie for it.
    return {"s": "10" * (N // 2)}
