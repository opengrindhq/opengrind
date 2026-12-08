"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
PEOPLE = 100


def company(k):
    # A distinct lowercase name for each k: a, b, ..., z, aa, ab, ...
    name = ""
    k += 1
    while k > 0:
        k, r = divmod(k - 1, 26)
        name = LETTERS[r] + name
    return name


def random_lists(rng):
    pool = [company(k) for k in range(600)]
    return {"favorite_companies": [rng.sample(pool, rng.int(1, 500)) for _ in range(PEOPLE)]}


def nested_lists(rng):
    # A few big lists; each person keeps a random part of one of them, so many people are inside others.
    pool = [company(k) for k in range(520)]
    bases = [rng.sample(pool, 400) for _ in range(8)]
    lists = []
    for _ in range(PEOPLE):
        base = bases[rng.int(0, 7)]
        lists.append(rng.sample(base, rng.int(1, 399)))
    return {"favorite_companies": lists}


def chain_lists(rng):
    # One shuffled order; person i holds the first i + 1 names, so each list sits inside the next one.
    pool = [company(k) for k in range(PEOPLE)]
    rng.shuffle(pool)
    return {"favorite_companies": [pool[: i + 1] for i in range(PEOPLE)]}
