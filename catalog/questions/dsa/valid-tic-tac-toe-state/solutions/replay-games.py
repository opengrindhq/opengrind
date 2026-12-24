def valid_tic_tac_toe(board):
    target = "".join(board)
    lines = ((0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6))
    seen = set()
    todo = [" " * 9]
    while todo:
        state = todo.pop()
        if state in seen:
            continue
        seen.add(state)
        if state == target:
            return True
        won = any(state[a] != " " and state[a] == state[b] == state[c] for a, b, c in lines)
        if won:
            continue  # the game is over: no more marks
        mark = "X" if state.count("X") == state.count("O") else "O"
        for i in range(9):
            if state[i] == " ":
                todo.append(state[:i] + mark + state[i + 1:])
    return False
