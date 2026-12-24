def push_dominoes(dominoes: str) -> str:
    # Wrong on purpose: each fall is written into the line at once, so a push runs many places in one second.
    state = list(dominoes)
    changed = True
    while changed:
        changed = False
        for i in range(len(state)):
            if state[i] != ".":
                continue
            from_left = i > 0 and state[i - 1] == "R"
            from_right = i < len(state) - 1 and state[i + 1] == "L"
            if from_left and not from_right:
                state[i] = "R"
                changed = True
            elif from_right and not from_left:
                state[i] = "L"
                changed = True
    return "".join(state)
