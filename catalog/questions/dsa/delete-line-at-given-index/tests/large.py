"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_file(rng):
    lines = []
    for _ in range(N):
        k = rng.int(1, 6)
        lines.append("".join(chr(97 + rng.int(0, 25)) for _ in range(k)))
    return {"text": "\n".join(lines), "index": rng.int(0, N - 1)}


def same_file(rng):
    # Every line is identical, so only the position tells the lines apart.
    return {"text": "\n".join(["same"] * N), "index": N - 1}


def numbered_file(rng):
    return {"text": "\n".join(str(i) for i in range(N)), "index": 50_000}
