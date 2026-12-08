def max_partition_factor(xs: list[int], ys: list[int]) -> int:
    n = len(xs)
    if n == 2:
        return 0

    def splittable(d: int) -> bool:
        # Pairs closer than d must land in different groups; check that a two-colouring exists.
        color = [-1] * n
        for start in range(n):
            if color[start] != -1:
                continue
            color[start] = 0
            stack = [start]
            while stack:
                u = stack.pop()
                for v in range(n):
                    if v == u or abs(xs[u] - xs[v]) + abs(ys[u] - ys[v]) >= d:
                        continue
                    if color[v] == -1:
                        color[v] = 1 - color[u]
                        stack.append(v)
                    elif color[v] == color[u]:
                        return False
        return True

    lo, hi = 0, 40001
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if splittable(mid):
            lo = mid
        else:
            hi = mid
    return lo
