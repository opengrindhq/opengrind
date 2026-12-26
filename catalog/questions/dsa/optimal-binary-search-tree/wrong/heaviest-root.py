def min_search_cost(keys: list[int], freq: list[int]) -> int:
    # Wrong on purpose: the heaviest key is always the root of its run.
    def cost(i, j):
        if i > j:
            return 0
        root = max(range(i, j + 1), key=lambda k: freq[k])
        weight = sum(freq[i:j + 1])
        return weight + cost(i, root - 1) + cost(root + 1, j)

    answer = cost(0, len(keys) - 1)
    return answer
