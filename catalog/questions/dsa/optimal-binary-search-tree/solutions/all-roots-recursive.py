def min_search_cost(keys: list[int], freq: list[int]) -> int:
    def best(i: int, j: int) -> int:
        if i > j:
            return 0
        total = sum(freq[i:j + 1])
        return total + min(best(i, r - 1) + best(r + 1, j) for r in range(i, j + 1))
    return best(0, len(keys) - 1)
