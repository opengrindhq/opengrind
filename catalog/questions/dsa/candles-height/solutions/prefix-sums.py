def candles_height(n: int, k: int, queries: list[list[int]]) -> int:
    diff = [0] * (n + 2)
    for left, right in queries:
        past = right + 1
        diff[left] += 1
        diff[past] -= 1
    above = k + 1
    heights = [0] * (n + 1)
    # at_k[i] and at_k1[i] count candles 1..i whose height is k or k+1.
    at_k = [0] * (n + 1)
    at_k1 = [0] * (n + 1)
    height = 0
    for i in range(1, n + 1):
        height += diff[i]
        heights[i] = height
        at_k[i] = at_k[i - 1] + (height == k)
        at_k1[i] = at_k1[i - 1] + (height == above)
    total = at_k[n]
    best = 0
    for left, right in queries:
        inside_k = at_k[right] - at_k[left - 1]
        inside_k1 = at_k1[right] - at_k1[left - 1]
        count = total - inside_k + inside_k1
        best = max(best, count)
    return best
