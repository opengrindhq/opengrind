def all_cells_dist_order(rows: int, cols: int, r_center: int, c_center: int) -> list[list[int]]:
    cells = []
    for r in range(rows):
        for c in range(cols):
            distance = abs(r - r_center) + abs(c - c_center)
            cells.append((distance, r, c))
    cells.sort()  # nearest first; cells at the same distance stay in row order
    answer = []
    for distance, r, c in cells:
        answer.append([r, c])
    return answer
