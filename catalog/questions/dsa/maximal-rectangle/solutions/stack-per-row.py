def maximal_rectangle(matrix: list[list[str]]) -> int:
    cols = len(matrix[0])
    heights = [0] * cols
    best = 0
    for r, row in enumerate(matrix):
        for c in range(cols):
            heights[c] = heights[c] + 1 if row[c] == "1" else 0
        stack = []  # columns still open; their heights rise from bottom to top
        for i in range(cols + 1):
            h = heights[i] if i < cols else 0  # past the last column, 0 closes the rest
            while stack and heights[stack[-1]] >= h:
                col = stack.pop()
                height = heights[col]
                left = stack[-1] + 1 if stack else 0
                right = i - 1
                width = right - left + 1
                area = height * width
                best = max(best, area)
            stack.append(i)
    return best
