def longest_common_subpath(n: int, paths: list[list[int]]) -> int:
    shortest = min(len(p) for p in paths)
    for length in range(shortest, 0, -1):
        common = None
        for path in paths:
            runs = {tuple(path[i:i + length]) for i in range(len(path) - length + 1)}
            common = runs if common is None else common & runs
        if common:
            return length
    return 0
