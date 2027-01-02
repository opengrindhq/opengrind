def visible_mountains(peaks: list[list[int]]) -> int:
    visible = 0
    for i in range(len(peaks)):
        x, y = peaks[i]
        cover = -1  # the position of the first mountain found that hides this one
        for j in range(len(peaks)):
            px, py = peaks[j]
            slope = py - abs(x - px)  # how high mountain j is right at x
            if j != i and y <= slope:
                cover = j
                break
        if cover == -1:
            visible += 1
    return visible
