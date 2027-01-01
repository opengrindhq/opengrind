from collections import deque


def min_operations(n: int, m: int) -> int:
    digits = len(str(n))
    size = 10 ** digits
    prime = [True] * size
    prime[0] = prime[1] = False
    for p in range(2, int(size ** 0.5) + 1):
        if prime[p]:
            prime[p * p::p] = [False] * len(range(p * p, size, p))  # every multiple of p from p * p on
    if prime[n] or prime[m]:
        return -1
    best = {n: n}  # the least total found so far for each value reached
    queue = deque([n])  # values whose neighbours still need a look, in the order they were added
    while queue:
        value = queue.popleft()
        for place in range(digits):
            unit = 10 ** place
            digit = value // unit % 10
            for step in (1, -1):
                if 0 <= digit + step <= 9:
                    nxt = value + step * unit
                    if prime[nxt]:
                        continue
                    total = best[value] + nxt
                    # A total no lower than the target's can't lead to a cheaper route.
                    if total < best.get(nxt, float("inf")) and total < best.get(m, float("inf")):
                        best[nxt] = total
                        if nxt != m:
                            queue.append(nxt)
    return best.get(m, -1)
