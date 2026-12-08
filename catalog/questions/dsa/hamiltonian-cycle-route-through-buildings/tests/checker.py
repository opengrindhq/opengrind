def check(args, expected, actual):
    xs = args['xs']
    ys = args['ys']
    adj = args['adjacent']
    n = len(xs)
    if expected == [[-1]]:
        return actual == [[-1]]
    if not isinstance(actual, list) or len(actual) != n + 1:
        return False
    where = {}
    for i in range(n):
        where[(xs[i], ys[i])] = i
    seq = []
    for p in actual:
        if not isinstance(p, list) or len(p) != 2 or (p[0], p[1]) not in where:
            return False
        seq.append(where[(p[0], p[1])])
    if seq[0] != 0 or seq[-1] != 0:
        return False
    if sorted(seq[:-1]) != list(range(n)):
        return False
    return all(adj[seq[k]][seq[k + 1]] == 1 for k in range(n))
