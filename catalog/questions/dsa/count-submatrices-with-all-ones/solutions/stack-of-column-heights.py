def num_submat(mat: list[list[int]]) -> int:
    width = len(mat[0])
    heights = [0] * width
    total = 0
    for r in range(len(mat)):
        for col in range(width):
            heights[col] = heights[col] + 1 if mat[r][col] else 0
        # ways[j]: all-ones rectangles with their bottom edge on this row and their right edge at column j.
        ways = [0] * width
        stack: list[int] = []
        for j in range(width):
            height = heights[j]
            while stack and heights[stack[-1]] >= height:
                stack.pop()
            prev = stack[-1] if stack else -1  # the nearest shorter column on the left
            carried = ways[prev] if prev >= 0 else 0  # rectangles that reach back over prev
            wide = j - prev
            fresh = height * wide  # rectangles that start after prev
            ways[j] = carried + fresh
            stack.append(j)
            total += ways[j]
    return total
