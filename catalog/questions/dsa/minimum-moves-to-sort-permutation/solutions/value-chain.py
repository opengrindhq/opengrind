def min_moves(arr: list[int]) -> int:
    n = len(arr)
    pos = [0] * (n + 1)
    for i, v in enumerate(arr):
        pos[v] = i
    best = run = 1
    for v in range(2, n + 1):
        run = run + 1 if pos[v - 1] < pos[v] else 1
        best = max(best, run)
    return n - best
