def video_stitching(clips: list[list[int]], time: int) -> int:
    # Wrong on purpose: the next clip is only considered if it starts exactly where the last one ended.
    cur, count = 0, 0
    while cur < time:
        options = [end for start, end in clips if start == cur]
        if not options or max(options) <= cur:
            return -1
        cur = max(options)
        count += 1
    return count
