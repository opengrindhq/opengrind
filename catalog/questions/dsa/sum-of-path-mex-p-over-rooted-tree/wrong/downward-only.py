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
    # Wrong on purpose: only paths that go down from each node are counted.
    n = len(values)
    children = [[] for _ in range(n)]
    for node, par in enumerate(parent):
        if par >= 0:
            children[par].append(node)
    result = []
    for start in range(n):
        total = 0
        stack = [(start, _bit(values[start]))]
        while stack:
            node, mask = stack.pop()
            total += _mex(mask)
            for child in children[node]:
                stack.append((child, mask | _bit(values[child])))
        result.append(total)
    return result
