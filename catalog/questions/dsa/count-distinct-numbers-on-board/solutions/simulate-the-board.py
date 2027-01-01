def distinct_integers(n: int) -> int:
    board = {n}
    pending = [n]
    while pending:
        x = pending.pop()
        remainders = [x % i for i in range(1, n + 1)]
        added = [i for i in range(1, n + 1) if remainders[i - 1] == 1 and i not in board]
        board.update(added)
        pending.extend(added)
    return len(board)
