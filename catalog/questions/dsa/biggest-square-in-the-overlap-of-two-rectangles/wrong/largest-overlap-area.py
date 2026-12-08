def largest_square_area(bottom_left: list[list[int]], top_right: list[list[int]]) -> int:
    # Wrong on purpose: the pair with the largest shared area is chosen, then its square is taken.
    best_area = 0
    best_side = 0
    n = len(bottom_left)
    for i in range(n):
        for j in range(i + 1, n):
            width = min(top_right[i][0], top_right[j][0]) - max(bottom_left[i][0], bottom_left[j][0])
            height = min(top_right[i][1], top_right[j][1]) - max(bottom_left[i][1], bottom_left[j][1])
            if width > 0 and height > 0 and width * height > best_area:
                best_area = width * height
                best_side = min(width, height)
    return best_side * best_side
