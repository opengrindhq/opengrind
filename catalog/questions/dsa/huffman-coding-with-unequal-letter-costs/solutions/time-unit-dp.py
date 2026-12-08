def min_expected_time(probs: list[float]) -> float:
    import sys
    sys.setrecursionlimit(10000)
    n = len(probs)
    p = sorted(probs, reverse=True)
    # rest[j] is the probability of the symbols j, j+1, ... that have no code yet.
    rest = [0.0] * (n + 1)
    for j in range(n - 1, -1, -1):
        rest[j] = rest[j + 1] + p[j]
    memo = {}

    def solve(done, a, b):
        # a positions are free now, b positions become free one unit later.
        if done == n and a == 0 and b == 0:
            return 0.0
        if (a == 0 and b == 0) or a + b > n - done:
            return float('inf')
        key = (done, a, b)
        if key in memo:
            return memo[key]
        best = float('inf')
        for k in range(a + 1):
            # k positions split into an A child and a B child; the other a - k become symbols.
            leaves = a - k
            if done + leaves <= n:
                cost = rest[done + leaves] + solve(done + leaves, b + k, k)
                best = min(best, cost)
        memo[key] = best
        return best

    return round(solve(0, 1, 0), 5)
