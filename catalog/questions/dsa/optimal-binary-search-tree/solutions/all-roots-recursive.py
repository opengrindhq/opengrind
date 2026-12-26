def min_search_cost(keys: list[int], freq: list[int]) -> int:
    def best_cost(i: int, j: int) -> int:
        # Cheapest tree for the keys at positions i through j.
        weight = sum(freq[i:j + 1])
        cheapest = float("inf")
        for r in range(i, j + 1):
            # The key at r goes on top. A side with no keys costs 0.
            left = best_cost(i, r - 1) if r > i else 0
            right = best_cost(r + 1, j) if r < j else 0
            # Every count of the run is paid once here; the sides pay for the deeper levels.
            total = weight + left + right
            cheapest = min(cheapest, total)
        cost = cheapest
        return cost

    answer = best_cost(0, len(keys) - 1)
    return answer
