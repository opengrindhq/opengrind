def exclusive_time(n: int, logs: list[str]) -> list[int]:
    # Wrong on purpose: credits each call with its whole run, including the time its own calls took.
    times = [0] * n
    running = []
    for log in logs:
        fid, kind, t = log.split(":")
        fid, t = int(fid), int(t)
        if kind == "start":
            running.append((fid, t))
        else:
            _, start = running.pop()
            span = t - start + 1
            times[fid] += span
    return times
