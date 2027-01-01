def largest_square_area(bottom_left: list[list[int]], top_right: list[list[int]]) -> int:
    n = len(bottom_left)
    best = 0
    group = []

    def visit(j, left, bottom, right, top):
        # Add rectangle j to the group: the shared part can only get smaller.
        nonlocal best
        group.append(j)
        left = max(left, bottom_left[j][0])
        bottom = max(bottom, bottom_left[j][1])
        right = min(right, top_right[j][0])
        top = min(top, top_right[j][1])
        width = right - left
        height = top - bottom
        side = min(width, height)
        if len(group) >= 2:
            area = side * side if side > 0 else 0
            best = max(best, area)
        if side > 0:
            for k in range(j + 1, n):
                visit(k, left, bottom, right, top)
        group.pop()

    for first in range(n):
        visit(first, bottom_left[first][0], bottom_left[first][1], top_right[first][0], top_right[first][1])
    return best
