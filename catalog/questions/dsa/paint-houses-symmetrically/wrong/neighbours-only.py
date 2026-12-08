def min_cost(n: int, cost: list[list[int]]) -> int:
    # Wrong on purpose: only the neighbour rule is kept, so the two ends of a mirror pair may share a colour.
    prev = cost[0][:]
    for i in range(1, n):
        prev = [cost[i][c] + min(prev[d] for d in range(3) if d != c) for c in range(3)]
    return min(prev)
