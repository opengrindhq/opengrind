def max_subarray_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: split the range at its middle and never count a subarray that crosses it.
    def solve(lo, hi):
        if lo == hi:
            return arr[lo]
        mid = (lo + hi) // 2
        return max(solve(lo, mid), solve(mid + 1, hi))
    return [solve(l, r) for l, r in queries]
