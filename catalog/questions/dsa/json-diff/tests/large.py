def random_pair(rng):
    alpha = "abcdefghijklmnopqrstuvwxyz"
    key = lambda i: alpha[i // 17576 % 26] + alpha[i // 676 % 26] + alpha[i // 26 % 26] + alpha[i % 26]
    pool = list(range(30000))
    rng.shuffle(pool)
    a_ids = pool[:20000]
    b_ids = pool[10000:]
    a = "{" + ", ".join('"%s": %d' % (key(i), rng.int(0, 9)) for i in a_ids) + "}"
    b = "{" + ", ".join('"%s": %d' % (key(i), rng.int(0, 9)) for i in b_ids) + "}"
    return {"a": a, "b": b}


def all_differ(rng):
    alpha = "abcdefghijklmnopqrstuvwxyz"
    key = lambda i: alpha[i // 17576 % 26] + alpha[i // 676 % 26] + alpha[i // 26 % 26] + alpha[i % 26]
    ids = list(range(20000))
    shuffled = list(ids)
    rng.shuffle(shuffled)
    a = "{" + ", ".join('"%s": %d' % (key(i), -1000000000) for i in ids) + "}"
    b = "{" + ", ".join('"%s": %d' % (key(i), 1000000000) for i in shuffled) + "}"
    return {"a": a, "b": b}


def disjoint_pair(rng):
    alpha = "abcdefghijklmnopqrstuvwxyz"
    key = lambda i: alpha[i // 17576 % 26] + alpha[i // 676 % 26] + alpha[i // 26 % 26] + alpha[i % 26]
    a_ids = list(range(20000))
    b_ids = list(range(20000, 40000))
    rng.shuffle(a_ids)
    rng.shuffle(b_ids)
    a = "{" + ", ".join('"%s": %d' % (key(i), rng.int(-1000000000, 1000000000)) for i in a_ids) + "}"
    b = "{" + ", ".join('"%s": %d' % (key(i), rng.int(-1000000000, 1000000000)) for i in b_ids) + "}"
    return {"a": a, "b": b}
