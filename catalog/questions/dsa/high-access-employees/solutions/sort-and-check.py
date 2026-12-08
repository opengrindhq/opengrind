def find_high_access_employees(access_times: list[list[str]]) -> list[str]:
    minutes_by_name: dict[str, list[int]] = {}
    for name, stamp in access_times:
        minutes = int(stamp[:2]) * 60 + int(stamp[2:])
        minutes_by_name.setdefault(name, []).append(minutes)
    high = []
    for name, times in minutes_by_name.items():
        times.sort()
        # Three accesses share a one-hour period when the first and the third are less than 60 minutes apart.
        if any(times[i + 2] - times[i] < 60 for i in range(len(times) - 2)):
            high.append(name)
    return high
