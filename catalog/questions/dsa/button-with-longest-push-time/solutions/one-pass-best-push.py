def button_with_longest_time(events: list[list[int]]) -> int:
    best_index = -1
    best_time = -1
    previous = 0
    for index, time in events:
        pushed = time - previous
        previous = time
        if pushed > best_time or (pushed == best_time and index < best_index):
            best_index = index
            best_time = pushed
    return best_index
