def min_moves(arr: list[int]) -> int:
    n = len(arr)
    pos = [0] * (n + 1)
    for i, value in enumerate(arr):
        pos[value] = i
    best = run = 1
    for v in range(2, n + 1):
        before = pos[v - 1]
        here = pos[v]
        run = run + 1 if before < here else 1
        best = max(best, run)
    moves = n - best
    return moves
