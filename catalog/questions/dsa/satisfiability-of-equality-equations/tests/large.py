"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 500


def _groups(rng):
    # Each letter belongs to one of six groups. Letters in one group are all equal, letters across groups differ.
    return [rng.int(0, 5) for _ in range(26)]


def _equation(rng, group):
    a = rng.int(0, 25)
    b = rng.int(0, 25)
    op = "==" if group[a] == group[b] else "!="
    return chr(97 + a) + op + chr(97 + b)


def consistent_partition(rng):
    group = _groups(rng)
    return {"equations": [_equation(rng, group) for _ in range(N)]}


def partition_with_break(rng):
    group = _groups(rng)
    equations = [_equation(rng, group) for _ in range(N - 3)]
    c = rng.int(2, 25)
    # a and b are tied through c, then declared different: a contradiction.
    equations += ["a==" + chr(97 + c), chr(97 + c) + "==b", "a!=b"]
    return {"equations": equations}


def all_same_letter(rng):
    return {"equations": ["z==z"] * N}
