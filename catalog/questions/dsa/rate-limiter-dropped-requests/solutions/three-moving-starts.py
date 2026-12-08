def count_dropped(timestamps: list[int]) -> int:
    limits = [(1, 3), (10, 20), (60, 60)]
    lows = [0, 0, 0]
    dropped = 0
    for i, t in enumerate(timestamps):
        over = False
        for k, (width, limit) in enumerate(limits):
            while timestamps[lows[k]] <= t - width:
                lows[k] += 1
            if i - lows[k] + 1 > limit:
                over = True
        if over:
            dropped += 1
    return dropped
