"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 15


def planted_truth(rng):
    # Some people are secretly good. A good person tells the truth about everyone they mention,
    # and a bad person says whatever comes up.
    good = [rng.int(0, 1) for _ in range(N)]
    rows = []
    for i in range(N):
        row = []
        for j in range(N):
            if i == j:
                row.append(2)
            elif good[i] and rng.int(0, 3) > 0:
                row.append(1 if good[j] else 0)
            elif good[i]:
                row.append(2)
            else:
                row.append(rng.int(0, 2))
        rows.append(row)
    return {"statements": rows}


def nobody_speaks(rng):
    # No statements at all, so everyone can be good.
    return {"statements": [[2 for _ in range(N)] for _ in range(N)]}


def all_accuse(rng):
    # Everyone says every other person is bad, so a good person can have no good company.
    return {"statements": [[2 if i == j else 0 for j in range(N)] for i in range(N)]}
