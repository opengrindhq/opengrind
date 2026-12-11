def random_merge(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    ids = rng.sample(range(-1000000000, 1000000001), 75000)
    a_ids = ids[:50000]
    b_ids = ids[25000:]
    rng.shuffle(b_ids)

    def build(i):
        parts = ['"id": %d' % i]
        for k in rng.sample(range(26), rng.int(0, 3)):
            parts.append('"%s": %d' % (letters[k], rng.int(-1000000000, 1000000000)))
        rng.shuffle(parts)
        return "{" + ", ".join(parts) + "}"

    return {"first": [build(i) for i in a_ids], "second": [build(i) for i in b_ids]}


def all_shared(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    ids = rng.sample(range(-100000, 100001), 50000)
    other = list(ids)
    rng.shuffle(other)

    def build(i):
        parts = ['"id": %d' % i]
        for k in rng.sample(range(26), 2):
            parts.append('"%s": %d' % (letters[k], rng.int(-2, 2)))
        return "{" + ", ".join(parts) + "}"

    return {"first": [build(i) for i in ids], "second": [build(i) for i in other]}


def id_only_disjoint(rng):
    ids = rng.sample(range(-1000000000, 1000000001), 200000)
    return {"first": ['{"id": %d}' % i for i in ids[:100000]],
            "second": ['{"id": %d}' % i for i in ids[100000:]]}
