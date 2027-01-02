def longest_common_subpath(n: int, paths: list[list[int]]) -> int:
    lo, hi = 0, min(len(p) for p in paths)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        common = None
        for path in paths:
            runs = {tuple(path[i:i + mid]) for i in range(len(path) - mid + 1)}
            common = runs if common is None else common & runs
        if common:
            lo = mid
        else:
            hi = mid - 1
    return lo
