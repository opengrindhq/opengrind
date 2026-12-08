def max_two_events(events):
    n = len(events)
    best = max(e[2] for e in events)
    for i in range(n):
        for j in range(n):
            if i != j and events[i][1] < events[j][0]:
                best = max(best, events[i][2] + events[j][2])
    return best
