def min_cost_windows(heights: list[int], k: int) -> list[int]:
    # Wrong on purpose: moves every pile to the window's average height instead of its middle height.
    result = []
    for start in range(len(heights) - k + 1):
        window = sorted(heights[start:start + k])
        average = sum(window) // k
        cost = sum(abs(height - average) for height in window)
        result.append(cost)
    return result
