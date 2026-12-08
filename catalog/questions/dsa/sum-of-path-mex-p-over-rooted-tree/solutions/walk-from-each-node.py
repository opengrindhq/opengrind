PRIMES = [2, 3, 5, 7]


def _bit(x):
    m = 0
    for i, p in enumerate(PRIMES):
        if x % p == 0:
            m |= 1 << i
    return m


def _mex(mask):
    for i, p in enumerate(PRIMES):
        if not (mask >> i) & 1:
            return p
    return 11


def sum_path_mex_p(parent: list[int], values: list[int]) -> list[int]:
    n = len(values)
    adj = [[] for _ in range(n)]
    for node, par in enumerate(parent):
        if par >= 0:
            adj[node].append(par)
            adj[par].append(node)
    result = []
    for start in range(n):
        total = 0
        stack = [(start, -1, _bit(values[start]))]
        while stack:
            node, prev, mask = stack.pop()
            total += _mex(mask)
            for nxt in adj[node]:
                if nxt != prev:
                    stack.append((nxt, node, mask | _bit(values[nxt])))
        result.append(total)
    return result
