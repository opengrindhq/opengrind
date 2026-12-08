def snakes_and_ladders(board):
    # Wrong on purpose: treats a snake or ladder as a choice, so the player may stay on the square.
    n = len(board)
    target = n * n

    def destination(square):
        row, col = divmod(square - 1, n)
        if row % 2 == 1:
            col = n - 1 - col
        value = board[n - 1 - row][col]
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
        for nxt in range(cur + 1, min(cur + 6, target) + 1):
            for after in (nxt, destination(nxt)):
                if dist[after] == -1:
                    dist[after] = dist[cur] + 1
                    order.append(after)
    return -1
