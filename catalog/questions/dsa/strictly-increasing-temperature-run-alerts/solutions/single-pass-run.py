def strict_run_alerts(temps: list[int]) -> list[int]:
    alerts = []
    run = 1
    for i in range(1, len(temps)):
        before = temps[i - 1]
        if temps[i] > before:
            run += 1
        else:
            run = 1
        if run >= 5:
            alerts.append(i)
    return alerts
