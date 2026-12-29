def min_smoke(colors: list[int]) -> int:
    def smoke(i: int, j: int) -> int:
        # Least smoke to merge potions i through j into one.
        if i == j:
            return 0
        cheapest = float("inf")
        for k in range(i, j):
            # The last merge comes after potion k. Each side is one potion by then.
            before = smoke(i, k)
            after = smoke(k + 1, j)
            left = sum(colors[i:k + 1]) % 100
            right = sum(colors[k + 1:j + 1]) % 100
            merge = left * right
            total = before + after + merge
            cheapest = min(cheapest, total)
        return cheapest

    least = smoke(0, len(colors) - 1)
    return least
