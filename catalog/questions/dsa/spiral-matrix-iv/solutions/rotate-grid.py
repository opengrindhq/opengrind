def spiral_matrix(m: int, n: int, head: ListNode) -> list[list[int]]:
    values = []
    node = head
    while node is not None:
        values.append(node.val)
        node = node.next
    grid = [[-1] * n for _ in range(m)]
    # Each cell is a (row, col) pair. Take the top row, then turn what is left a quarter turn
    # anticlockwise so its right side becomes the new top, and repeat.
    rest = [[(r, c) for c in range(n)] for r in range(m)]
    order = []
    while rest:
        top_row = rest[0]
        order.extend(top_row)
        rest = [list(row) for row in zip(*rest[1:])][::-1]
    for (r, c), value in zip(order, values):
        grid[r][c] = value
    return grid
