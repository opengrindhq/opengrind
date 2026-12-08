"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200


def random_string(rng):
    return {"s": "".join("ID"[rng.int(0, 1)] for _ in range(N))}


def zigzag(rng):
    # Alternating letters: every step turns, so no run is longer than one.
    return {"s": "ID" * (N // 2)}


def long_runs(rng):
    # Runs of rises and falls with lengths drawn at random, so the string has no short repeat.
    out = []
    while len(out) < N:
        out.append("I" * rng.int(1, 6))
        out.append("D" * rng.int(1, 6))
    return {"s": "".join(out)[:N]}
