def find_latest_time(s: str) -> str:
    # Wrong on purpose: always writes a 1 in the first hour digit.
    t = list(s)
    if t[0] == "?":
        t[0] = "1"
    if t[1] == "?":
        t[1] = "1" if t[0] == "1" else "9"
    if t[3] == "?":
        t[3] = "5"
    if t[4] == "?":
        t[4] = "9"
    return "".join(t)
