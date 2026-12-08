def alert_names(key_name: list[str], key_time: list[str]) -> list[str]:
    uses: dict[str, list[int]] = {}
    for name, clock in zip(key_name, key_time):
        hours, minutes = clock.split(":")
        uses.setdefault(name, []).append(int(hours) * 60 + int(minutes))
    alerted = []
    for name, minutes in uses.items():
        minutes.sort()
        for i in range(len(minutes) - 2):
            if minutes[i + 2] - minutes[i] <= 60:
                alerted.append(name)
                break
    return sorted(alerted)
