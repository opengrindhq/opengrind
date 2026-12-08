def count_dropped(timestamps: list[int]) -> int:
    # Wrong on purpose: dropped requests are left out of every later count.
    limits = [(1, 3), (10, 20), (60, 60)]
    accepted = []
    dropped = 0
    for t in timestamps:
        over = False
        for width, limit in limits:
            recent = [a for a in accepted if a > t - width]
            if len(recent) >= limit:
                over = True
        if over:
            dropped += 1
        else:
            accepted.append(t)
    return dropped
