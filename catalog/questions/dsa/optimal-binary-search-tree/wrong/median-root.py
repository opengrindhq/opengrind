def min_search_cost(keys: list[int], freq: list[int]) -> int:
    # Wrong on purpose: the middle key is always the root, whatever its search count.
    def cost(i, j):
        if i > j:
            return 0
        mid = (i + j) // 2
        return sum(freq[i:j + 1]) + cost(i, mid - 1) + cost(mid + 1, j)
    return cost(0, len(keys) - 1)
