def min_insertions(s: str) -> int:
    def cost(i, j):
        if i >= j:
            return 0
        if s[i] == s[j]:
            return cost(i + 1, j - 1)
        return 1 + min(cost(i + 1, j), cost(i, j - 1))

    return cost(0, len(s) - 1)
