N = 2000


def big_mixed(rng):
    n = 2000
    values = [1000000000 - 3 * i for i in range(n)]
    rng.shuffle(values)
    queries = []
    for _ in range(2000):
        if rng.int(0, 2) == 0:
            queries.append([2, rng.int(0, n - 1)])
        else:
            a = rng.int(0, n - 1)
            b = rng.int(0, n - 2)
            if b >= a:
                b += 1
            queries.append([1, values[a], values[b]])
    return {"values": values, "queries": queries}


def big_to_front(rng):
    n = 2000
    values = [1000000000 - 3 * i for i in range(n)]
    rng.shuffle(values)
    target = values[0]
    queries = []
    for _ in range(2000):
        if rng.int(0, 4) == 0:
            queries.append([2, rng.int(0, n - 1)])
        else:
            queries.append([1, values[rng.int(1, n - 1)], target])
    return {"values": values, "queries": queries}


def big_reads(rng):
    n = 2000
    values = [1000000000 - 3 * i for i in range(n)]
    rng.shuffle(values)
    queries = [[2, rng.int(0, n - 1)] for _ in range(2000)]
    return {"values": values, "queries": queries}
