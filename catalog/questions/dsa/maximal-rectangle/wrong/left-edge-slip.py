def maximal_rectangle(matrix: list[list[str]]) -> int:
    # Wrong on purpose: takes the left edge as the position under the popped column, not one past it.
    cols = len(matrix[0])
    heights = [0] * cols
    best = 0
    for row in matrix:
        for c in range(cols):
            heights[c] = heights[c] + 1 if row[c] == "1" else 0
        stack = []
        for i in range(cols + 1):
            h = heights[i] if i < cols else 0
            while stack and heights[stack[-1]] >= h:
                top = stack.pop()
                left = stack[-1] if stack else 0
                best = max(best, heights[top] * (i - left))
            stack.append(i)
    return best
