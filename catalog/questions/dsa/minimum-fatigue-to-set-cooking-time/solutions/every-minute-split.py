def min_fatigue_to_set_time(start_at, move_cost, push_cost, target_seconds):
    # Every minute value from 0 to 99, kept only if the seconds it leaves fit in two digits.
    ways = [(m, target_seconds - 60 * m) for m in range(100) if 0 <= target_seconds - 60 * m <= 99]
    best = None
    for minutes, seconds in ways:
        digits = f"{minutes:02d}{seconds:02d}"
        # Leading zeros only add presses, so the press list starts at its first non-zero digit.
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
