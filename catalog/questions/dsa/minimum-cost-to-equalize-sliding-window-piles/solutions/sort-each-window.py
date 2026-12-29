def min_cost_windows(heights: list[int], k: int) -> list[int]:
    result = []
    middle = (k - 1) // 2
    for start in range(len(heights) - k + 1):
        window = sorted(heights[start:start + k])
        level = window[middle]
        moves = [abs(height - level) for height in window]
        cost = sum(moves)
        result.append(cost)
    return result
