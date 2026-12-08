from collections import deque


def min_integer(num: str, k: int) -> str:
    n = len(num)
    # Fenwick tree over the original positions: 1 while the digit there is still unplaced.
    tree = [0] * (n + 1)

    def update(i: int, delta: int) -> None:
        i += 1
        while i <= n:
            tree[i] += delta
            i += i & -i

    def unplaced_before(p: int) -> int:
        total = 0
        while p > 0:
            total += tree[p]
            p -= p & -p
        return total

    for i in range(n):
        update(i, 1)
    # Original positions of each digit, earliest first.
    where = [deque() for _ in range(10)]
    for i, ch in enumerate(num):
        where[int(ch)].append(i)

    out = []
    for _ in range(n):
        for d in range(10):
            if where[d]:
                p = where[d][0]
                cost = unplaced_before(p)
                if cost <= k:
                    k -= cost
                    where[d].popleft()
                    update(p, -1)
                    out.append(str(d))
                    break
    return "".join(out)
