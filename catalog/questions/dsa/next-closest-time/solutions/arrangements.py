def next_closest_time(time: str) -> str:
    digits = [time[0], time[1], time[3], time[4]]
    now = int(time[:2]) * 60 + int(time[3:])
    hours = [a + b for a in digits for b in digits if int(a + b) < 24]
    minutes = [c + d for c in digits for d in digits if int(c + d) < 60]
    best_gap, best = 1441, time
    for hour in hours:
        for minute in minutes:
            t = int(hour) * 60 + int(minute)
            ahead = t - now
            gap = ahead if ahead > 0 else ahead + 1440
            if gap < best_gap:
                best_gap, best = gap, hour + ":" + minute
    return best
