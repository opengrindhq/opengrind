def max_two_events(events):
    n = len(events)
    best = max(e[2] for e in events)
    for i in range(n):
        _, end, value = events[i]
        for j in range(n):
            if i != j and end < events[j][0]:
                best = max(best, value + events[j][2])
    return best
