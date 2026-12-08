"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _gene(rng):
    return "".join("ACGT"[rng.int(0, 3)] for _ in range(8))


def random_genes(rng):
    start = _gene(rng)
    bank = [_gene(rng) for _ in range(10)]
    return {"start_gene": start, "end_gene": bank[rng.int(0, 9)], "bank": bank}


def one_change_genes(rng):
    # Every bank gene is one letter away from the start, so the walk is short and many routes tie.
    start = "AAAAAAAA"
    bank = []
    for _ in range(10):
        pos = rng.int(0, 7)
        letter = "CGT"[rng.int(0, 2)]
        bank.append(start[:pos] + letter + start[pos + 1:])
    return {"start_gene": start, "end_gene": bank[rng.int(0, 9)], "bank": bank}
