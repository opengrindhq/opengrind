def strange_printer(s: str) -> int:
    def solve(i: int, j: int) -> int:
        # The fewest turns that leave s[i..j] on the strip.
        if i > j:
            return 0
        rest = solve(i + 1, j)
        alone = 1 + rest  # print s[i] in its own turn
        best = alone
        for k in range(i + 1, j + 1):
            if s[k] == s[i]:
                # The turn that prints s[k] starts early enough to print s[i] too.
                between = solve(i + 1, k - 1)
                onward = solve(k, j)
                shared = between + onward
                best = min(best, shared)
        return best

    return solve(0, len(s) - 1)
