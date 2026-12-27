def count_dropped(timestamps: list[int]) -> int:
    widths = [1, 10, 60]
    limits = [3, 20, 60]
    dropped = 0
    for i, t in enumerate(timestamps):
        counts = [0, 0, 0]
        over = False
        for k in range(3):
            counts[k] = sum(1 for j in range(i + 1) if timestamps[j] > t - widths[k])
            if counts[k] > limits[k]:
                over = True
        if over:
            dropped += 1
    return dropped
