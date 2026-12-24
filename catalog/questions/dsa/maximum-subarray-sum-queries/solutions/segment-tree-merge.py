def max_subarray_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    n = len(arr)
    # tree[node] sums up one stretch of the list as (total, best prefix, best suffix, best subarray).
    # The children of a node are at 2 * node and 2 * node + 1.
    tree = [None] * (4 * n)

    def join(a, b):
        # None stands for a part with nothing of the range in it.
        if a is None or b is None:
            return a or b
        (a_total, a_prefix, a_suffix, a_best), (b_total, b_prefix, b_suffix, b_best) = a, b
        return (a_total + b_total, max(a_prefix, a_total + b_prefix),
                max(b_suffix, b_total + a_suffix), max(a_best, b_best, a_suffix + b_prefix))

    def build(node, lo, hi):
        if lo == hi:
            tree[node] = (arr[lo], arr[lo], arr[lo], arr[lo])
            return tree[node]
        mid = (lo + hi) // 2
        left = build(2 * node, lo, mid)
        right = build(2 * node + 1, mid + 1, hi)
        tree[node] = joined = join(left, right)
        return joined

    def query(node, lo, hi, l, r):
        if r < lo or hi < l:
            part = None
        elif l <= lo and hi <= r:
            part = tree[node]
        else:
            mid = (lo + hi) // 2
            left = query(2 * node, lo, mid, l, r)
            right = query(2 * node + 1, mid + 1, hi, l, r)
            part = join(left, right)
        return part

    build(1, 0, n - 1)
    return [query(1, 0, n - 1, l, r)[3] for l, r in queries]
