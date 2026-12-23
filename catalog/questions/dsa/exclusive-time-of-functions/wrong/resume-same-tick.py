def exclusive_time(n: int, logs: list[str]) -> list[int]:
    # Wrong on purpose: after a call ends, the caller resumes at that same tick, so the tick is charged twice.
    times = [0] * n
    running = []
    free = 0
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
            free = t
    return times
