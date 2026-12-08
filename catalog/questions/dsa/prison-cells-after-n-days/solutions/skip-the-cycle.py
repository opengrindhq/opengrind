def prison_after_n_days(cells, n):
    def step(state):
        inner = [1 if state[i - 1] == state[i + 1] else 0 for i in range(1, len(state) - 1)]
        return [0] + inner + [0]

    state = list(cells)
    seen = {}
    day = 0
    while day < n:
        key = tuple(state)
        if key in seen:
            # The row on this day already appeared, so the rows repeat every `period` days.
            period = day - seen[key]
            for _ in range((n - day) % period):
                state = step(state)
            return state
        seen[key] = day
        state = step(state)
        day += 1
    return state
