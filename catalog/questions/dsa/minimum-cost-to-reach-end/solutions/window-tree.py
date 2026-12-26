from bisect import bisect_left, bisect_right


def min_cost(arr: list[int], k: int) -> int:
    n = len(arr)
    order = sorted(range(n), key=lambda i: arr[i])
    values = [arr[i] for i in order]
    pos = [0] * n
    for p, i in enumerate(order):
        pos[i] = p
    size = 1
    while size < n:
        size *= 2
    INF = 10**15
    below = [INF] * (2 * size)
    above = [INF] * (2 * size)

    def update(tree, p, v):
        p += size
        tree[p] = v
        p //= 2
        while p:
            tree[p] = min(tree[2 * p], tree[2 * p + 1])
            p //= 2

    def query(tree, l, r):
        res = INF
        l += size
        r += size
        while l < r:
            if l & 1:
                res = min(res, tree[l])
                l += 1
            if r & 1:
                r -= 1
                res = min(res, tree[r])
            l //= 2
            r //= 2
        return res

    dp = [0] * n
    for j in range(1, n):
        i = j - 1
        height = arr[i]
        update(below, pos[i], dp[i] - height)
        update(above, pos[i], dp[i] + height)
        if j - 1 - k >= 0:
            old = j - 1 - k
            update(below, pos[old], INF)
            update(above, pos[old], INF)
        hi = bisect_right(values, arr[j])
        lo = bisect_left(values, arr[j])
        under = query(below, 0, hi)
        over = query(above, lo, n)
        up = under + arr[j]
        down = over - arr[j]
        dp[j] = min(up, down)
    return dp[n - 1]
