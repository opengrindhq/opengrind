"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 100_000


def random_characters(rng):
    # Attack and defense both spread over the full range: many characters are weak, and many are not.
    return {"properties": [[rng.int(1, LIMIT), rng.int(1, LIMIT)] for _ in range(N)]}


def staircase(rng):
    # Every attack is different and every defense falls as attack rises: no character is weak.
    props = [[i + 1, LIMIT - i] for i in range(N)]
    rng.shuffle(props)
    return {"properties": props}


def few_attacks(rng):
    # Only three attack values, so attacks tie a lot; a tie must never count as a win.
    return {"properties": [[rng.int(1, 3), rng.int(1, LIMIT)] for _ in range(N)]}
