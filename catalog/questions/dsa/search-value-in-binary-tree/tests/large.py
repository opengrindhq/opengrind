N = 100000


def random_tree(rng):
    out = [rng.int(0, 10000)]
    i = 0
    while i < len(out) and len(out) < N:
        if out[i] != -1:
            for _ in range(2):
                if rng.int(0, 2) > 0:
                    out.append(rng.int(0, 10000))
                else:
                    out.append(-1)
        i += 1
    return {"tree": out[:N], "x": rng.int(0, 10000)}


def skewed_chain(rng):
    vals = [rng.int(0, 10000) for _ in range(50000)]
    out = [vals[0]]
    for v in vals[1:]:
        out.append(v)
        out.append(-1)
    return {"tree": out, "x": vals[-1]}


def full_values(rng):
    return {"tree": [rng.int(0, 10000) for _ in range(N)], "x": -1}
