def seconds_to_remove_occurrences(s):
    seconds = 0
    while "01" in s:
        cells = list(s)
        i = 0
        while i < len(cells) - 1:
            if cells[i] == "0" and cells[i + 1] == "1":
                cells[i], cells[i + 1] = "1", "0"
                i += 2  # the 1 of this pair cannot start another 01 this second
            else:
                i += 1
        s = "".join(cells)
        seconds += 1
    return seconds
