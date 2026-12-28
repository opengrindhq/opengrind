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
    neighbours = [[] for _ in range(n)]
    for node, par in enumerate(parent):
        if par >= 0:
            neighbours[node].append(par)
            neighbours[par].append(node)
    cover = [COVERED[value] for value in values]
    answer = []
    for start in range(n):
        missing = [0] * n
        stack = [(start, -1, cover[start])]
        while stack:
            node, previous, s = stack.pop()
            missing[node] = MISSING[s]
            for nxt in neighbours[node]:
                if nxt != previous:
                    stack.append((nxt, node, s | cover[nxt]))
        total = sum(missing)
        answer.append(total)
    return answer
