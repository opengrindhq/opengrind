def min_cost(n: int, cost: list[list[int]]) -> int:
    # A state is (colour of the left house, colour of the right house) in the current pair; the two differ.
    pairs = [(a, b) for a in range(3) for b in range(3) if a != b]
    best = {(a, b): cost[0][a] + cost[n - 1][b] for a, b in pairs}
    for i in range(1, n // 2):
        j = n - 1 - i
        best = {
            (a, b): min(best[(pa, pb)] for pa, pb in pairs if pa != a and pb != b) + cost[i][a] + cost[j][b]
            for a, b in pairs
        }
    return min(best.values())
