def min_increments(n: int, cost: list[int]) -> int:
    def dearest(node: int) -> int:
        # The cost of the dearest path from this node down to a leaf.
        if 2 * node > n:
            return cost[node - 1]
        return cost[node - 1] + max(dearest(2 * node), dearest(2 * node + 1))

    total = 0
    for i in range(1, n // 2 + 1):
        left, right = dearest(2 * i), dearest(2 * i + 1)
        # One raise on the cheaper child lifts every path on its side, so the gap is all there is to pay here.
        gap = abs(left - right)
        total += gap
    return total
