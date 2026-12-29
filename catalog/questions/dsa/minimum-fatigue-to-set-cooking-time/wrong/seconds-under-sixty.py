def min_fatigue_to_set_time(start_at, move_cost, push_cost, target_seconds):
    # Wrong on purpose: only seconds under 60 are accepted, the way a clock reads.
    ways = [(m, target_seconds - 60 * m) for m in range(100) if 0 <= target_seconds - 60 * m < 60]
    best = None
    for minutes, seconds in ways:
        digits = f"{minutes:02d}{seconds:02d}"
        presses = digits.lstrip("0")
        finger, cost = start_at, 0
        for ch in presses:
            key = int(ch)
            move = 0 if key == finger else move_cost
            spent = move + push_cost
            cost += spent
            finger = key
        if best is None or cost < best:
            best = cost
    return best
