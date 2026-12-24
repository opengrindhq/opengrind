def push_dominoes(dominoes: str) -> str:
    state = dominoes
    while True:
        # Every fall in this second is judged by the line as it stood at the start of it.
        cells = list(state)
        for i in range(len(state)):
            if state[i] != ".":
                continue
            from_left = i > 0 and state[i - 1] == "R"
            from_right = i < len(state) - 1 and state[i + 1] == "L"
            if from_left and not from_right:
                cells[i] = "R"
            elif from_right and not from_left:
                cells[i] = "L"
        after = "".join(cells)
        if after == state:
            return state
        state = after
