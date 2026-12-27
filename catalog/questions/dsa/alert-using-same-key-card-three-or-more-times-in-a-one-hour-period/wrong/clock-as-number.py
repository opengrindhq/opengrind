def alert_names(key_name: list[str], key_time: list[str]) -> list[str]:
    # Wrong on purpose: reads HH:MM as the number HHMM, so the spans are not in minutes.
    uses: dict[str, list[int]] = {}
    for name, clock in zip(key_name, key_time):
        number = int(clock.replace(":", ""))
        uses.setdefault(name, []).append(number)
    alerted = []
    for name, times in uses.items():
        times.sort()
        for i in range(len(times) - 2):
            span = times[i + 2] - times[i]
            if span <= 60:
                alerted.append(name)
                break
    return sorted(alerted)
