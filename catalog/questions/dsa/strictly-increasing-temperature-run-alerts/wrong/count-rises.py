def strict_run_alerts(temps: list[int]) -> list[int]:
    # Wrong on purpose: counts rises between readings, and fires one rise too late.
    alerts = []
    rises = 0
    for i in range(1, len(temps)):
        before = temps[i - 1]
        if temps[i] > before:
            rises += 1
        else:
            rises = 0
        if rises >= 5:
            alerts.append(i)
    return alerts
