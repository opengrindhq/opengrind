"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 2000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def run_with_bc(rng):
    # A long run of one letter with "bc" in the middle: many palindromes sit inside the run, none of them spans the "bc".
    return {"s": "a" * 1000 + "bc" + "a" * (N - 1002)}


def ab_repeat(rng):
    return {"s": "ab" * (N // 2)}
