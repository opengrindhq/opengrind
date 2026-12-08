def video_stitching(clips: list[list[int]], time: int) -> int:
    # best[t] is the fewest clips that cover the stretch from 0 to t.
    unreachable = float("inf")
    best = [unreachable] * (time + 1)
    best[0] = 0
    for t in range(1, time + 1):
        # The last clip used must contain t, and the clips before it must cover up to where it starts.
        for start, end in clips:
            if start < t <= end and best[start] < unreachable:
                best[t] = min(best[t], best[start] + 1)
    return best[time] if best[time] < unreachable else -1
