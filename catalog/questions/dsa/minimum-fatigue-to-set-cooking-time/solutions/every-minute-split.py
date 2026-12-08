def min_fatigue_to_set_time(start_at, move_cost, push_cost, target_seconds):
    best = None
    for minutes in range(100):
        seconds = target_seconds - 60 * minutes
        if not 0 <= seconds <= 99:
            continue
        # Leading zeros only add presses, so the press list starts at its first non-zero digit.
        presses = f"{minutes:02d}{seconds:02d}".lstrip("0")
        finger, cost = start_at, 0
        for ch in presses:
            digit = int(ch)
            if digit != finger:
                cost += move_cost
                finger = digit
            cost += push_cost
        if best is None or cost < best:
            best = cost
    return best
