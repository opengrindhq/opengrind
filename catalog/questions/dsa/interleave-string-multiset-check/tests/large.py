"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_yes(rng):
    a = [chr(65 + rng.int(0, 25)) for _ in range(100)]
    b = [chr(65 + rng.int(0, 25)) for _ in range(100)]
    c = a + b
    rng.shuffle(c)
    return {"a": "".join(a), "b": "".join(b), "c": "".join(c)}


def random_no(rng):
    a = [chr(65 + rng.int(0, 25)) for _ in range(100)]
    b = [chr(65 + rng.int(0, 25)) for _ in range(100)]
    c = a + b
    rng.shuffle(c)
    # Swap one letter for a different one, so the counts no longer match.
    c[0] = "A" if c[0] != "A" else "B"
    return {"a": "".join(a), "b": "".join(b), "c": "".join(c)}


def all_z(rng):
    return {"a": "Z" * 100, "b": "Z" * 100, "c": "Z" * 200}
