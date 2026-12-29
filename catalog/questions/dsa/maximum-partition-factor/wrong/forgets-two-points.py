def max_partition_factor(xs: list[int], ys: list[int]) -> int:
    # Wrong on purpose: no special case for two points, so the single pair always splits.
    n = len(xs)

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
                # Too close to u, and not in the other group yet.
                close = [v for v in range(n) if v != u and abs(xs[u] - xs[v]) + abs(ys[u] - ys[v]) < d
                         and color[v] != 1 - color[u]]
                for v in close:
                    if color[v] == color[u]:
                        return False
                    color[v] = 1 - color[u]
                    stack.append(v)
        return True

    lo, hi = 0, 40001
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if splittable(mid):
            lo = mid
        else:
            hi = mid
    answer = lo  # lo splits, and hi = lo + 1 does not
    return answer
