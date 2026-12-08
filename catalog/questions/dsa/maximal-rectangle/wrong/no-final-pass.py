def maximal_rectangle(matrix: list[list[str]]) -> int:
    # Wrong on purpose: never empties the stack at the end of a row, so blocks that reach the last column are lost.
    cols = len(matrix[0])
    heights = [0] * cols
    best = 0
    for row in matrix:
        for c in range(cols):
            heights[c] = heights[c] + 1 if row[c] == "1" else 0
        stack = []
        for i in range(cols):
            h = heights[i]
            while stack and heights[stack[-1]] >= h:
                top = stack.pop()
                left = stack[-1] + 1 if stack else 0
                best = max(best, heights[top] * (i - left))
            stack.append(i)
    return best
