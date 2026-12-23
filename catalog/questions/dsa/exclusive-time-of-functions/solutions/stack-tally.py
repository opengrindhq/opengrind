def exclusive_time(n: int, logs: list[str]) -> list[int]:
    times = [0] * n
    running = []
    free = 0  # the first time not yet charged to any call
    for log in logs:
        fid, kind, t = log.split(":")
        fid, t = int(fid), int(t)
        if kind == "start":
            if running:
                owner, charged = running[-1], t - free
                times[owner] += charged
            running.append(fid)
            free = t
        else:
            owner, charged = running.pop(), t - free + 1
            times[owner] += charged
            free = t + 1
    return times
