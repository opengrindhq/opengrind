def distribute_candies(n: int, limit: int) -> int:
    def ways(total: int) -> int:
        # Ways to give `total` candies to three children with no cap.
        return (total + 2) * (total + 1) // 2 if total >= 0 else 0

    over = limit + 1
    return ways(n) - 3 * ways(n - over) + 3 * ways(n - 2 * over) - ways(n - 3 * over)
