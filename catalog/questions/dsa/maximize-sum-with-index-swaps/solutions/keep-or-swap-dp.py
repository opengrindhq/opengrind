def max_sum(arr1: list[int], arr2: list[int]) -> int:
    # best[s]: the best score so far when index i is kept (s = 0) or swapped (s = 1).
    n = len(arr1)

    def top(i, s):
        return arr1[i] if s == 0 else arr2[i]

    def bottom(i, s):
        return arr2[i] if s == 0 else arr1[i]

    best = [abs(arr1[0] - arr2[0])] * 2
    for i in range(1, n):
        next_best = [0, 0]
        for t in range(2):
            from_prev = max(best[s] + abs(top(i, t) - bottom(i - 1, s)) for s in range(2))
            next_best[t] = from_prev + abs(top(i, t) - bottom(i, t))
        best = next_best
    return max(best)
