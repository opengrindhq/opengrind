def dest_city(paths: list[list[str]]) -> str:
    # Wrong on purpose: compares lowercased names, so case differences vanish.
    starts = {a.lower() for a, _ in paths}
    for _, b in paths:
        if b.lower() not in starts:
            return b
    return ""
