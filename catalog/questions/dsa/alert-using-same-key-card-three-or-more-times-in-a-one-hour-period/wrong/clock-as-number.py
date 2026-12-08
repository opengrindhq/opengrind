def alert_names(key_name: list[str], key_time: list[str]) -> list[str]:
    # Wrong on purpose: reads HH:MM as the number HHMM, so the gaps are not minutes.
    uses: dict[str, list[int]] = {}
    for name, clock in zip(key_name, key_time):
        uses.setdefault(name, []).append(int(clock.replace(":", "")))
    alerted = []
    for name, values in uses.items():
        values.sort()
        for i in range(len(values) - 2):
            if values[i + 2] - values[i] <= 60:
                alerted.append(name)
                break
    return sorted(alerted)
