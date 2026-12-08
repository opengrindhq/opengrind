def next_closest_time(time: str) -> str:
    allowed = set(time) - {":"}
    now = int(time[:2]) * 60 + int(time[3:])
    for step in range(1, 1441):
        t = (now + step) % 1440
        text = f"{t // 60:02d}:{t % 60:02d}"
        if set(text[3:]) <= allowed:  # only the minute's digits are checked
            return text
    return time
