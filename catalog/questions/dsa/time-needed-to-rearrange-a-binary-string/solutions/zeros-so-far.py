def seconds_to_remove_occurrences(s):
    seconds = 0  # when the latest 1 reaches its final place
    zeros = 0
    for ch in s:
        if ch == "0":
            zeros += 1
        elif zeros:
            behind = seconds + 1  # one second after the 1 ahead, at the earliest
            seconds = max(behind, zeros)
    return seconds
