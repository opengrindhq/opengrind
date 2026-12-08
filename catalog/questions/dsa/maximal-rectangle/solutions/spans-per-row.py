def maximal_rectangle(matrix: list[list[str]]) -> int:
    cols = len(matrix[0])
    heights = [0] * cols
    best = 0
    for row in matrix:
        for c in range(cols):
            heights[c] = heights[c] + 1 if row[c] == "1" else 0
        for left in range(cols):
            low = heights[left]
            for right in range(left, cols):
                low = min(low, heights[right])
                best = max(best, low * (right - left + 1))
    return best
