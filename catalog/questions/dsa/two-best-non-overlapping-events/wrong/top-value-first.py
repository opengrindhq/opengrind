def max_two_events(events):
    # Wrong on purpose: takes the single most valuable event, then the best event that doesn't clash with it.
    top = max(events, key=lambda e: e[2])
    best = top[2]
    for start, end, value in events:
        if end < top[0] or start > top[1]:
            best = max(best, top[2] + value)
    return best
