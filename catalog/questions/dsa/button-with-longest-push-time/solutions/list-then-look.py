def button_with_longest_time(events: list[list[int]]) -> int:
    times = [events[0][1]]  # the first press counts from time 0
    for i in range(1, len(events)):
        previous = events[i - 1][1]
        time = events[i][1]
        times.append(time - previous)
    longest = max(times)
    best_index = min(events[i][0] for i in range(len(events)) if times[i] == longest)
    return best_index
