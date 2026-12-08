def min_cost_windows(heights: list[int], k: int) -> list[int]:
    # Wrong on purpose: moves every pile to the window's average height instead of its middle height.
    result = []
    for i in range(len(heights) - k + 1):
        window = heights[i:i + k]
        target = sum(window) // k
        result.append(sum(abs(h - target) for h in window))
    return result
