def max_path_length(coordinates: list[list[int]], k: int) -> int:
    n = len(coordinates)
    ys = sorted({y for _, y in coordinates})
    m = len(ys)
    rank = {y: i + 1 for i, y in enumerate(ys)}
    order = sorted(range(n), key=lambda i: coordinates[i][0])

    def longest_ending(sweep: list[int], key_rank: list[int]) -> list[int]:
        # Points come in increasing x (groups of equal x are handled together), so a stored
        # point always has a smaller x; the tree gives the best stored path with a smaller key.
        tree = [0] * (m + 1)
        best = [0] * n
        start = 0
        while start < n:
            end = start
            x = coordinates[sweep[start]][0]
            while end < n and coordinates[sweep[end]][0] == x:
                end += 1
            for t in range(start, end):
                p = sweep[t]
                i, res = key_rank[p] - 1, 0
                while i > 0:
                    res = max(res, tree[i])
                    i -= i & -i
                best[p] = res + 1
            for t in range(start, end):
                p = sweep[t]
                i = key_rank[p]
                while i <= m:
                    tree[i] = max(tree[i], best[p])
                    i += i & -i
            start = end
        return best

    before = longest_ending(order, [rank[y] for _, y in coordinates])
    mirror = [m + 1 - rank[y] for _, y in coordinates]
    after = longest_ending(order[::-1], mirror)
    return before[k] + after[k] - 1
