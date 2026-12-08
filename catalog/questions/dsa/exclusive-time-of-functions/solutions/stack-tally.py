def exclusive_time(n: int, logs: list[str]) -> list[int]:
    times = [0] * n
    running = []
    free = 0  # the first time not yet charged to any call
    for log in logs:
        fid, kind, t = log.split(":")
        fid, t = int(fid), int(t)
        if kind == "start":
            if running:
                times[running[-1]] += t - free
            running.append(fid)
            free = t
        else:
            times[running.pop()] += t - free + 1
            free = t + 1
    return times
