def button_with_longest_time(events: list[list[int]]) -> int:
    # Wrong on purpose: the clock starts at the first press, so the first press is never measured.
    best_index = -1
    best_time = -1
    previous = events[0][1]
    for index, time in events[1:]:
        pushed = time - previous
        previous = time
        if pushed > best_time or (pushed == best_time and index < best_index):
            best_index = index
            best_time = pushed
    return best_index
