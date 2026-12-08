def alert_names(key_name: list[str], key_time: list[str]) -> list[str]:
    minutes = [int(clock[:2]) * 60 + int(clock[3:]) for clock in key_time]
    alerted = set()
    for i, name in enumerate(key_name):
        inside = [j for j in range(len(key_name))
                  if key_name[j] == name and 0 <= minutes[j] - minutes[i] <= 60]
        if len(inside) >= 3:
            alerted.add(name)
    return sorted(alerted)
