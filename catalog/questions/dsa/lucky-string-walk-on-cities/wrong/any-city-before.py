def min_mismatches(codes: list[str], roads: list[list[int]], target: str) -> int:
    n = len(codes)
    k = len(target) // 3

    def cost(city, start):
        return sum(codes[city][i] != target[start + i] for i in range(3))

    best = [cost(c, 0) for c in range(n)]
    for t in range(1, k):
        reach = min(best)
        best = [reach + cost(c, 3 * t) for c in range(n)]
    return min(best)
