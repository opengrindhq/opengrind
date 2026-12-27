def count_dropped(timestamps: list[int]) -> int:
    # Wrong on purpose: dropped requests are left out of every later count.
    widths = [1, 10, 60]
    limits = [3, 20, 60]
    accepted = []
    dropped = 0
    for arrived, t in enumerate(timestamps, start=1):
        counts = [1 + sum(1 for a in accepted if a > t - width) for width in widths]
        over = counts[0] > limits[0] or counts[1] > limits[1] or counts[2] > limits[2]
        if over:
            dropped += 1
            left_out = arrived  # the mistake: this request is never counted again
        else:
            accepted.append(t)
    return dropped
