def video_stitching(clips: list[list[int]], time: int) -> int:
    # Wrong on purpose: takes the first clip in the list that continues the cover, not the one that reaches furthest.
    cur, count = 0, 0
    while cur < time:
        nxt = None
        for start, end in clips:
            if start <= cur < end:
                nxt = end
                break
        if nxt is None:
            return -1
        cur = nxt
        count += 1
    return count
