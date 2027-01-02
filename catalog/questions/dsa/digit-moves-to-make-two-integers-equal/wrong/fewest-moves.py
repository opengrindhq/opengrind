from collections import deque


def min_operations(n: int, m: int) -> int:
    # Wrong on purpose: each value keeps the total of the first route to reach it, which has the fewest moves.
    digits = len(str(n))
    size = 10 ** digits
    prime = [True] * size
    prime[0] = prime[1] = False
    for p in range(2, int(size ** 0.5) + 1):
        if prime[p]:
            for multiple in range(p * p, size, p):
                prime[multiple] = False
    if prime[n] or prime[m]:
        return -1
    best = {n: n}
    queue = deque([n])
    while queue:
        value = queue.popleft()
        if value == m:
            return best[m]
        for place in range(digits):
            unit = 10 ** place
            digit = value // unit % 10
            for step in (1, -1):
                if 0 <= digit + step <= 9:
                    nxt = value + step * unit
                    if not prime[nxt] and nxt not in best:
                        best[nxt] = best[value] + nxt
                        queue.append(nxt)
    return -1
