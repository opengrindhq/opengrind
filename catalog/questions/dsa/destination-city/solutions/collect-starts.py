def dest_city(paths: list[list[str]]) -> str:
    starts = set()
    for a, _ in paths:
        starts.add(a)
    for _, b in paths:
        if b not in starts:
            return b
    return ""
