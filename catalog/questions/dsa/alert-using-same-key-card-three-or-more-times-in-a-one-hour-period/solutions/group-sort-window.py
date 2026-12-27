def alert_names(key_name: list[str], key_time: list[str]) -> list[str]:
    uses: dict[str, list[int]] = {}
    for name, clock in zip(key_name, key_time):
        hours, minutes = map(int, clock.split(":"))
        minute = hours * 60 + minutes
        uses.setdefault(name, []).append(minute)
    alerted = []
    for name, times in uses.items():
        times.sort()
        for i in range(len(times) - 2):
            span = times[i + 2] - times[i]
            if span <= 60:
                alerted.append(name)
                break
    return sorted(alerted)
