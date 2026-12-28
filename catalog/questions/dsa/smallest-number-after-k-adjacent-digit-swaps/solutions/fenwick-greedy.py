def min_integer(num: str, k: int) -> str:
    n = len(num)
    # Fenwick tree over the original positions: 1 while the digit there is still unplaced.
    tree = [0] * (n + 1)

    def update(i: int, delta: int) -> None:
        j = i + 1
        while j <= n:
            tree[j] += delta
            j += j & -j

    def unplaced_before(p: int) -> int:
        total = 0
        j = p
        while j > 0:
            total += tree[j]
            j -= j & -j
        return total

    # Original positions of each digit, earliest first. head[d] is the next one to place.
    where = [[] for _ in range(10)]
    head = [0] * 10
    for i in range(n):
        update(i, 1)
        where[int(num[i])].append(i)

    out = []
    for step in range(n):
        for d in range(10):
            if head[d] < len(where[d]):
                p = where[d][head[d]]
                cost = unplaced_before(p)
                affordable = cost <= k
                if affordable:
                    k -= cost
                    head[d] += 1
                    update(p, -1)
                    out.append(str(d))
                    break
    return "".join(out)
