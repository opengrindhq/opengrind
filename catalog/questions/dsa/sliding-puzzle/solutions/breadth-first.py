from collections import deque


def sliding_puzzle(board: list[list[int]]) -> int:
    # A board is written as six digits: the top row, then the bottom row.
    start = "".join(str(tile) for row in board for tile in row)
    goal = "123450"
    # The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
    neighbours = [[1, 3], [0, 2, 4], [1, 5], [0, 4], [1, 3, 5], [2, 4]]
    steps = {start: 0}
    waiting = deque([start])
    while waiting:
        state = waiting.popleft()
        if state == goal:
            return steps[state]
        zero = state.index("0")
        for other in neighbours[zero]:
            cells = list(state)
            cells[zero], cells[other] = cells[other], cells[zero]
            nxt = "".join(cells)
            if nxt not in steps:
                steps[nxt] = steps[state] + 1
                waiting.append(nxt)
    return -1
