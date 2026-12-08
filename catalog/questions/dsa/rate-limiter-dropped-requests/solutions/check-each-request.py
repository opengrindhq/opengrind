def count_dropped(timestamps: list[int]) -> int:
    dropped = 0
    for i, t in enumerate(timestamps):
        for width, limit in ((1, 3), (10, 20), (60, 60)):
            count = sum(1 for s in timestamps[: i + 1] if s > t - width)
            if count > limit:
                dropped += 1
                break
    return dropped
