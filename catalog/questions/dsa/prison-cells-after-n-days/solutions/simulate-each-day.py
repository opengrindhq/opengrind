def prison_after_n_days(cells, n):
    state = list(cells)
    for _ in range(n):
        # A separate row for the new day, so every cell reads yesterday's values.
        next_state = [0] * len(state)
        for i in range(1, len(state) - 1):
            left = state[i - 1]
            right = state[i + 1]
            next_state[i] = 1 if left == right else 0
        state = next_state
    return state
