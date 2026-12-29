def min_lines(points: list[list[int]]) -> int:
    # Wrong on purpose: always takes the line with the most points still left, and never thinks again.
    n = len(points)
    order = sorted(range(n), key=lambda k: points[k])
    lines = [[k for k in order if (points[j][0] - points[i][0]) * (points[k][1] - points[i][1])
              == (points[j][1] - points[i][1]) * (points[k][0] - points[i][0])]
             for i in range(n) for j in range(i + 1, n)] or [[0]]
    done = []
    used = 0
    while len(done) < n:
        fullest = max(lines, key=lambda line: len(set(line) - set(done)))
        new = [k for k in fullest if k not in done]
        done = done + new
        used += 1
    return used
