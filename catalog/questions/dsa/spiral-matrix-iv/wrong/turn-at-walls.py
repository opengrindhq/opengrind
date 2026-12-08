def spiral_matrix(m: int, n: int, head: ListNode) -> list[list[int]]:
    # Wrong on purpose: it turns only at the edge of the grid, never at a cell that is already written.
    grid = [[-1] * n for _ in range(m)]
    r, c = 0, 0
    dr, dc = 0, 1
    node = head
    while node is not None:
        grid[r][c] = node.val
        node = node.next
        nr, nc = r + dr, c + dc
        if not (0 <= nr < m and 0 <= nc < n):
            dr, dc = dc, -dr
            nr, nc = r + dr, c + dc
        r, c = nr, nc
    return grid
