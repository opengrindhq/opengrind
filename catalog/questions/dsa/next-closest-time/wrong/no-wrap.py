def next_closest_time(time: str) -> str:
    allowed = set(time) - {":"}
    now = int(time[:2]) * 60 + int(time[3:])
    for t in range(now + 1, 1440):
        text = f"{t // 60:02d}:{t % 60:02d}"
        if set(text) - {":"} <= allowed:
            return text
    return time  # nothing later today: give up and return the input
