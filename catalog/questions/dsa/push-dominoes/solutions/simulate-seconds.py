def push_dominoes(dominoes: str) -> str:
    state = dominoes
    while True:
        n = len(state)
        nxt = list(state)
        for i in range(n):
            if state[i] != ".":
                continue
            from_left = i > 0 and state[i - 1] == "R"
            from_right = i < n - 1 and state[i + 1] == "L"
            if from_left and not from_right:
                nxt[i] = "R"
            elif from_right and not from_left:
                nxt[i] = "L"
        after = "".join(nxt)
        if after == state:
            return state
        state = after
