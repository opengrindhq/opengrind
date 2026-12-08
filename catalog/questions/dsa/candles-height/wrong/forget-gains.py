def candles_height(n: int, k: int, queries: list[list[int]]) -> int:
    # Wrong on purpose: removing a query can lift candles from k+1 to k, and this ignores that.
    diff = [0] * (n + 2)
    for left, right in queries:
        diff[left] += 1
        diff[right + 1] -= 1
    height = 0
    heights = []
    for i in range(1, n + 1):
        height += diff[i]
        heights.append(height)
    total = sum(1 for h in heights if h == k)
    best = 0
    for left, right in queries:
        inside = sum(1 for i in range(left, right + 1) if heights[i - 1] == k)
        best = max(best, total - inside)
    return best
