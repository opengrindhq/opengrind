def candles_height(n: int, k: int, queries: list[list[int]]) -> int:
    heights = [0] * (n + 1)
    for left, right in queries:
        for i in range(left, right + 1):
            heights[i] += 1
    best = 0
    for left, right in queries:
        after = heights[:]
        for i in range(left, right + 1):
            after[i] -= 1
        count = 0
        for i in range(1, n + 1):
            if after[i] == k:
                count += 1
        best = max(best, count)
    return best
