def find_latest_time(s: str) -> str:
    # Wrong on purpose: writes a 5 in the last minute digit instead of a 9.
    t = list(s)
    if t[0] == "?":
        t[0] = "1" if t[1] in "?01" else "0"
    if t[1] == "?":
        t[1] = "1" if t[0] == "1" else "9"
    if t[3] == "?":
        t[3] = "5"
    if t[4] == "?":
        t[4] = "5"
    return "".join(t)
