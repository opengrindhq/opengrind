def min_cost_windows(heights: list[int], k: int) -> list[int]:
    result = []
    for i in range(len(heights) - k + 1):
        window = sorted(heights[i:i + k])
        target = window[(k - 1) // 2]
        result.append(sum(abs(h - target) for h in window))
    return result
