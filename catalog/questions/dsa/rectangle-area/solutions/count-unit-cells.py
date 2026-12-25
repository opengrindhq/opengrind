def compute_area(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2):
    count = 0
    for x in range(min(ax1, bx1), max(ax2, bx2)):
        in_column = 0
        for y in range(min(ay1, by1), max(ay2, by2)):
            # (x, y) is the square's bottom-left corner. The right and top edges are left out.
            in_a = ax1 <= x < ax2 and ay1 <= y < ay2
            in_b = bx1 <= x < bx2 and by1 <= y < by2
            if in_a or in_b:
                in_column += 1
        count += in_column
    return count
