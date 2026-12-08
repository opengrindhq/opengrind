N = 100_000


def chain_deep(rng):
    parent = [-1] + list(range(N - 1))
    deleted = rng.sample(list(range(1, N)), 40_000)
    return {"parent": parent, "deleted": deleted}


def random_tree(rng):
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    deleted = rng.sample(list(range(1, N)), rng.int(0, 50_000))
    return {"parent": parent, "deleted": deleted}


def caterpillar(rng):
    spine = N // 2
    parent = [-1]
    for i in range(1, N):
        if i < spine:
            parent.append(i - 1)
        else:
            parent.append(rng.int(0, spine - 1))
    deleted = rng.sample(list(range(1, N)), 30_000)
    return {"parent": parent, "deleted": deleted}
