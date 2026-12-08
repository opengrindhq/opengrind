def min_sessions(tasks: list[int], session_time: int) -> int:
    # Wrong on purpose: longest first, one open session at a time, and earlier sessions are never reused.
    sessions = 1
    used = 0
    for t in sorted(tasks, reverse=True):
        if used + t > session_time:
            sessions += 1
            used = 0
        used += t
    return sessions
