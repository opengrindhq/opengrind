def find_high_access_employees(access_times: list[list[str]]) -> list[str]:
    minutes_by_name: dict[str, list[int]] = {}
    for name, stamp in access_times:
        hour, minute = int(stamp[:2]), int(stamp[2:])
        minutes = hour * 60 + minute
        minutes_by_name.setdefault(name, []).append(minutes)
    high = []
    for name, times in minutes_by_name.items():
        times.sort()
        for i in range(len(times) - 2):
            # Three accesses share a one-hour period when the first and the third are less than 60 minutes apart.
            earliest, latest = times[i], times[i + 2]
            span = latest - earliest
            if span < 60:
                high.append(name)
                break
    return high
