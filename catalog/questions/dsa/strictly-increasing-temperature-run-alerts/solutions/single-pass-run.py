def strict_run_alerts(temps: list[int]) -> list[int]:
    alerts = []
    run = 1
    for i in range(1, len(temps)):
        if temps[i] > temps[i - 1]:
            run += 1
        else:
            run = 1
        if run >= 5:
            alerts.append(i)
    return alerts
