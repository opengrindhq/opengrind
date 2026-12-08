def video_stitching(clips: list[list[int]], time: int) -> int:
    # furthest[p] is the furthest end among clips that start at point p.
    furthest = [0] * (time + 1)
    for start, end in clips:
        if start <= time:
            furthest[start] = max(furthest[start], end)
    count = 0
    covered = 0  # everything before this point is covered
    reach = 0  # furthest end among clips that start at or before the current point
    for point in range(time):
        reach = max(reach, furthest[point])
        if point == covered:
            # The cover has run out here: take the furthest clip that reaches past this point.
            if reach <= point:
                return -1
            count += 1
            covered = reach
            if covered >= time:
                break
    return count if covered >= time else -1
