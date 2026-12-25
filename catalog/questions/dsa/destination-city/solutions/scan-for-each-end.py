def dest_city(paths: list[list[str]]) -> str:
    for _, end in paths:
        leaves = False  # does any path leave this city?
        for start, _ in paths:
            if start == end:
                leaves = True
                break
        if not leaves:
            return end
    return ""
