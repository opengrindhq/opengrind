def sliding_puzzle(board: list[list[int]]) -> int:
    # Wrong on purpose: returns the length of the first path a depth-first search finds, not the shortest.
    start = "".join(str(tile) for row in board for tile in row)
    goal = "123450"
    neighbours = [[1, 3], [0, 2, 4], [1, 5], [0, 4], [1, 3, 5], [2, 4]]
    seen = {start}

    def search(state, steps):
        if state == goal:
            return steps
        zero = state.index("0")
        for other in neighbours[zero]:
            cells = list(state)
            cells[zero], cells[other] = cells[other], cells[zero]
            nxt = "".join(cells)
            if nxt not in seen:
                seen.add(nxt)
                found = search(nxt, steps + 1)
                if found >= 0:
                    return found
        return -1

    return search(start, 0)
