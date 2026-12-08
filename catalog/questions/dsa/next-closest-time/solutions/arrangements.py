def next_closest_time(time: str) -> str:
    digits = [time[0], time[1], time[3], time[4]]
    now = int(time[:2]) * 60 + int(time[3:])
    best_gap, best = 1441, now
    for a in digits:
        for b in digits:
            for c in digits:
                for d in digits:
                    hour, minute = int(a + b), int(c + d)
                    if hour >= 24 or minute >= 60:
                        continue
                    t = hour * 60 + minute
                    gap = (t - now) % 1440 or 1440
                    if gap < best_gap:
                        best_gap, best = gap, t
    return f"{best // 60:02d}:{best % 60:02d}"
