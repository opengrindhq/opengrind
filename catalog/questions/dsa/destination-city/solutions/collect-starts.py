def dest_city(paths: list[list[str]]) -> str:
    starts = set()
    for start, _ in paths:
        starts.add(start)
    for _, end in paths:
        if end not in starts:
            return end  # no path leaves this city
    return ""
