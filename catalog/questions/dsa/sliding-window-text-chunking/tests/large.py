"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def _text(rng, n):
    return "".join(chr(rng.int(97, 122)) for _ in range(n))


def random_wide(rng):
    # Long chunks that overlap by half: about 200 chunks of 1000 characters.
    return {"text": _text(rng, N), "size": 1000, "overlap": 500}


def random_fine(rng):
    # Short chunks that step by 4: about 25,000 chunks.
    return {"text": _text(rng, N), "size": 7, "overlap": 3}


def random_single_step(rng):
    # No overlap at all, at the largest size.
    return {"text": _text(rng, N), "size": 1000, "overlap": 0}
