def strange_printer(s):
    def solve(i, j):
        if i > j:
            return 0
        best = 1 + solve(i + 1, j)
        for k in range(i + 1, j + 1):
            if s[k] == s[i]:
                best = min(best, solve(i + 1, k - 1) + solve(k, j))
        return best

    return solve(0, len(s) - 1)
