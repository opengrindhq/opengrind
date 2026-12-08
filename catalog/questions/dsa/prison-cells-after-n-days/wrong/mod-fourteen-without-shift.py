def prison_after_n_days(cells, n):
    # Wrong on purpose: reduces n modulo fourteen but forgets that day fourteen is not the start.
    def step(state):
        inner = [1 if state[i - 1] == state[i + 1] else 0 for i in range(1, len(state) - 1)]
        return [0] + inner + [0]

    state = list(cells)
    for _ in range(n % 14):
        state = step(state)
    return state
