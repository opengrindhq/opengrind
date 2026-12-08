def max_subarray_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    n = len(arr)
    # Each node summarises its stretch as (total, best prefix, best suffix, best subarray).
    def combine(a, b):
        if a is None:
            return b
        if b is None:
            return a
        at, ap, asuf, ab = a
        bt, bp, bsuf, bb = b
        return (at + bt, max(ap, at + bp), max(bsuf, bt + asuf), max(ab, bb, asuf + bp))
    tree = [None] * (4 * n)
    def build(node, lo, hi):
        if lo == hi:
            tree[node] = (arr[lo], arr[lo], arr[lo], arr[lo])
            return
        mid = (lo + hi) // 2
        build(2 * node, lo, mid)
        build(2 * node + 1, mid + 1, hi)
        tree[node] = combine(tree[2 * node], tree[2 * node + 1])
    def query(node, lo, hi, l, r):
        if r < lo or hi < l:
            return None
        if l <= lo and hi <= r:
            return tree[node]
        mid = (lo + hi) // 2
        return combine(query(2 * node, lo, mid, l, r), query(2 * node + 1, mid + 1, hi, l, r))
    build(1, 0, n - 1)
    return [query(1, 0, n - 1, l, r)[3] for l, r in queries]
