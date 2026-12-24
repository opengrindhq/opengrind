def snakes_and_ladders(board: list[list[int]]) -> int:
    n = len(board)
    target = n * n

    def destination(square: int) -> int:
        row, col = divmod(square - 1, n)  # row counts up from the bottom
        if row % 2 == 1:
            col = n - 1 - col  # every second row runs right to left
        from_top = n - 1 - row
        value = board[from_top][col]
        return square if value == -1 else value

    dist = [-1] * (target + 1)
    dist[1] = 0
    order = [1]
    head = 0
    while head < len(order):
        cur = order[head]
        head += 1
        if cur == target:
            return dist[cur]
        rolls = dist[cur] + 1
        reach = min(cur + 6, target)
        for nxt in range(cur + 1, reach + 1):
            after = destination(nxt)  # at most one snake or ladder per roll
            if dist[after] == -1:
                dist[after] = rolls
                order.append(after)
    return -1
