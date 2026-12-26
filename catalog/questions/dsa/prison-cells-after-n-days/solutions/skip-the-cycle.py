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
            # This row already appeared on day `first`, so the rows repeat every `period` days.
            first = seen[key]
            period = day - first
            days_left = n - day
            remaining = days_left % period
            for _ in range(remaining):
                state = step(state)
                day += 1
            # Day n is some whole loops after this day, so it has the same row.
            return state
        seen[key] = day
        state = step(state)
        day += 1
    return state
