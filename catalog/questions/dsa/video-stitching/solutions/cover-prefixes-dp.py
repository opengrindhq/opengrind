def video_stitching(clips: list[list[int]], time: int) -> int:
    # best[t] is the fewest clips that cover the stretch from 0 to t.
    unreachable = float("inf")
    best = [0] + [unreachable] * time
    for t in range(1, time + 1):
        fewest = unreachable
        came_from = 0  # where the last clip starts, in the cheapest cover found
        for start, end in clips:
            # The last clip must show the second just before t, and the clips before it cover 0 to its start.
            if start < t <= end and best[start] + 1 < fewest:
                fewest = best[start] + 1
                came_from = start
        best[t] = fewest
    return best[time] if best[time] < unreachable else -1
