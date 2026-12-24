def mct_from_leaf_values(arr: list[int]) -> int:
    def best(i: int, j: int) -> int:
        # Cheapest tree over the leaves at positions i through j.
        if i == j:
            return 0
        cheapest = float("inf")
        for k in range(i, j):
            # The root splits the leaves after position k.
            before = best(i, k)
            after = best(k + 1, j)
            left = max(arr[i:k + 1])
            right = max(arr[k + 1:j + 1])
            join = left * right
            total = before + after + join
            cheapest = min(cheapest, total)
        return cheapest

    least = best(0, len(arr) - 1)
    return least
