def distinct_integers(n: int) -> int:
    board = {n}
    pending = [n]
    while pending:
        x = pending.pop()
        for i in range(2, n + 1):
            if x % i == 1 and i not in board:
                board.add(i)
                pending.append(i)
    return len(board)
