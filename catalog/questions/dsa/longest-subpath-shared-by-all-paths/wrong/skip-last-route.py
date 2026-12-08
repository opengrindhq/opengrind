def longest_common_subpath(n: int, paths: list[list[int]]) -> int:
    # Wrong on purpose: the loop over the other routes stops one short, so the last friend's route is never checked.
    def runs(route: list[int], length: int) -> set[tuple]:
        return {tuple(route[i:i + length]) for i in range(len(route) - length + 1)}

    lo, hi = 0, min(len(p) for p in paths)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        common = runs(paths[0], mid)
        for route in paths[1:len(paths) - 1]:
            common &= runs(route, mid)
        if common:
            lo = mid
        else:
            hi = mid - 1
    return lo
