def min_search_cost(keys: list[int], freq: list[int]) -> int:
    # Wrong on purpose: the heaviest key is always the root of its range.
    def cost(i, j):
        if i > j:
            return 0
        root = max(range(i, j + 1), key=lambda k: freq[k])
        return sum(freq[i:j + 1]) + cost(i, root - 1) + cost(root + 1, j)
    return cost(0, len(keys) - 1)
