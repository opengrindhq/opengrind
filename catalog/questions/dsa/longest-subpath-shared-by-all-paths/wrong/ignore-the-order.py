def longest_common_subpath(n: int, paths: list[list[int]]) -> int:
    # Wrong on purpose: each run is sorted before it is compared, so runs with the same cities in another order look equal.
    def runs(route: list[int], length: int) -> set[tuple]:
        return {tuple(sorted(route[i:i + length])) for i in range(len(route) - length + 1)}

    for length in range(min(len(p) for p in paths), 0, -1):
        common = runs(paths[0], length)
        for route in paths[1:]:
            common &= runs(route, length)
        if common:
            return length
    return 0
