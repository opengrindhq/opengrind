def num_submat(mat: list[list[int]]) -> int:
    width = len(mat[0])
    heights = [0] * width
    total = 0
    for row in mat:
        for j in range(width):
            heights[j] = heights[j] + 1 if row[j] else 0
        # ways[j]: all-ones rectangles with their bottom edge on this row and their right edge at column j.
        ways = [0] * width
        stack: list[int] = []
        for j in range(width):
            while stack and heights[stack[-1]] >= heights[j]:
                stack.pop()
            prev = stack[-1] if stack else -1
            ways[j] = (ways[prev] if prev >= 0 else 0) + heights[j] * (j - prev)
            stack.append(j)
            total += ways[j]
    return total
