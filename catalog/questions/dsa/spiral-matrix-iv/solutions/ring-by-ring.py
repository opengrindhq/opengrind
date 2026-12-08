def spiral_matrix(m: int, n: int, head: ListNode) -> list[list[int]]:
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    grid = [[-1] * n for _ in range(m)]
    top, bottom, left, right = 0, m - 1, 0, n - 1
    k = 0
    while top <= bottom and left <= right and k < len(values):
        # One ring, clockwise from its top-left corner. Corners appear once.
        ring = [(top, c) for c in range(left, right + 1)]
        ring += [(r, right) for r in range(top + 1, bottom + 1)]
        if top < bottom:
            ring += [(bottom, c) for c in range(right - 1, left - 1, -1)]
        if left < right:
            ring += [(r, left) for r in range(bottom - 1, top, -1)]
        for r, c in ring:
            if k == len(values):
                break
            grid[r][c] = values[k]
            k += 1
        top, bottom, left, right = top + 1, bottom - 1, left + 1, right - 1
    return grid
