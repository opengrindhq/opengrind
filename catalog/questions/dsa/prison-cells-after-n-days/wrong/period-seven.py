def prison_after_n_days(cells, n):
    # Wrong on purpose: assumes the row repeats every seven days after day one.
    def step(state):
        inner = [1 if state[i - 1] == state[i + 1] else 0 for i in range(1, len(state) - 1)]
        return [0] + inner + [0]

    state = step(list(cells))
    for _ in range((n - 1) % 7):
        state = step(state)
    return state
