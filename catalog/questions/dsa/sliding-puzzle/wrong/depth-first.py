def sliding_puzzle(board: list[list[int]]) -> int:
    # Wrong on purpose: returns the length of the first path a depth-first search finds, not the shortest.
    start = tuple(board[0] + board[1])
    goal = (1, 2, 3, 4, 5, 0)
    neighbours = {0: (1, 3), 1: (0, 2, 4), 2: (1, 5), 3: (0, 4), 4: (1, 3, 5), 5: (2, 4)}
    seen = {start}

    def search(state, steps):
        if state == goal:
            return steps
        zero = state.index(0)
        for other in neighbours[zero]:
            nxt = list(state)
            nxt[zero], nxt[other] = nxt[other], nxt[zero]
            nxt = tuple(nxt)
            if nxt not in seen:
                seen.add(nxt)
                found = search(nxt, steps + 1)
                if found >= 0:
                    return found
        return -1

    return search(start, 0)
