from collections import deque


def sliding_puzzle(board: list[list[int]]) -> int:
    start = tuple(board[0] + board[1])
    goal = (1, 2, 3, 4, 5, 0)
    # The cells next to each cell, numbered 0 to 5 across the top row and then the bottom row.
    neighbours = {0: (1, 3), 1: (0, 2, 4), 2: (1, 5), 3: (0, 4), 4: (1, 3, 5), 5: (2, 4)}
    steps = {start: 0}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        if state == goal:
            return steps[state]
        zero = state.index(0)
        for other in neighbours[zero]:
            nxt = list(state)
            nxt[zero], nxt[other] = nxt[other], nxt[zero]
            nxt = tuple(nxt)
            if nxt not in steps:
                steps[nxt] = steps[state] + 1
                queue.append(nxt)
    return -1
