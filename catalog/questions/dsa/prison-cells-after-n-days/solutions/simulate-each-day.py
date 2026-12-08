def prison_after_n_days(cells, n):
    state = list(cells)
    for _ in range(n):
        inner = [1 if state[i - 1] == state[i + 1] else 0 for i in range(1, len(state) - 1)]
        state = [0] + inner + [0]
    return state
