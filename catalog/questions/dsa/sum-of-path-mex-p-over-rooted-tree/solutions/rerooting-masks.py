PRIMES = [2, 3, 5, 7]


def _covered(value):
    # Bit i is set when PRIMES[i] divides the value.
    s = 0
    for i, prime in enumerate(PRIMES):
        if value % prime == 0:
            s |= 1 << i
    return s


def _smallest_missing(s):
    for i, prime in enumerate(PRIMES):
        if not (s >> i) & 1:
            return prime
    return 11


# Both are looked up again and again, so work each out once: values stop at 10, and there are 16 sets of four primes.
COVERED = [_covered(value) for value in range(11)]
MISSING = [_smallest_missing(s) for s in range(16)]


def sum_path_mex_p(parent: list[int], values: list[int]) -> list[int]:
    n = len(values)
    children = [[] for _ in range(n)]
    root = 0
    for node, par in enumerate(parent):
        if par < 0:
            root = node
        else:
            children[par].append(node)
    cover = [COVERED[value] for value in values]
    order = [root]
    for node in order:
        order.extend(children[node])

    # down[u][s]: nodes v in u's subtree whose path from u covers exactly the primes in set s
    down = [[0] * 16 for _ in range(n)]
    for u in reversed(order):
        down[u][cover[u]] += 1
        for child in children[u]:
            for s in range(16):
                down[u][s | cover[u]] += down[child][s]

    # out[c][s]: nodes v outside c's subtree whose path from c covers exactly set s
    out = [[0] * 16 for _ in range(n)]
    for p in order:
        below = [0] * 16
        for child in children[p]:
            below = [below[s] + down[child][s] for s in range(16)]
        for c in children[p]:
            # rest[s]: the same count from p, for every node outside c's subtree
            rest = out[p][:]
            rest[cover[p]] += 1
            for s in range(16):
                rest[s | cover[p]] += below[s] - down[c][s]
            for s in range(16):
                out[c][s | cover[c]] += rest[s]

    answer = []
    for node in range(n):
        counts = [down[node][s] + out[node][s] for s in range(16)]
        answer.append(sum(counts[s] * MISSING[s] for s in range(16)))
    return answer
