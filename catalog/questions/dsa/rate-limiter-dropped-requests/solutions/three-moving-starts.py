def count_dropped(timestamps: list[int]) -> int:
    widths = [1, 10, 60]
    limits = [3, 20, 60]
    lows = [0, 0, 0]  # where each window starts in the list
    counts = [0, 0, 0]
    dropped = 0
    for i, t in enumerate(timestamps):
        over = False
        for k in range(3):
            # A time too old for this request is too old for every later one.
            while timestamps[lows[k]] <= t - widths[k]:
                lows[k] += 1
            counts[k] = i - lows[k] + 1
            if counts[k] > limits[k]:
                over = True
        if over:
            dropped += 1
    return dropped
