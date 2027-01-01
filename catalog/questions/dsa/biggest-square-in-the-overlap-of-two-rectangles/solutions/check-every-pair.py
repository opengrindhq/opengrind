def largest_square_area(bottom_left: list[list[int]], top_right: list[list[int]]) -> int:
    best = 0
    n = len(bottom_left)
    for i in range(n - 1):
        for j in range(i + 1, n):
            left = max(bottom_left[i][0], bottom_left[j][0])
            right = min(top_right[i][0], top_right[j][0])
            bottom = max(bottom_left[i][1], bottom_left[j][1])
            top = min(top_right[i][1], top_right[j][1])
            width = right - left
            height = top - bottom
            side = min(width, height)
            if side > 0:
                best = max(best, side * side)
    return best
