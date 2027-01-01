def draw_diamonds(cases: list[list[int]]) -> list[str]:
    # Wrong on purpose: the row and column counts are swapped.
    out = []
    for r, c, s in cases:
        edge = s - 1
        for row in range(c):
            for i in range(2 * s):
                dy = s - 1 - i if i < s else i - s
                piece = ""
                for j in range(2 * s):
                    dx = s - 1 - j if j < s else j - s
                    d = dy + dx
                    if d < edge:
                        piece += "o"
                    elif d > edge:
                        piece += "e"
                    elif (i < s) == (j < s):
                        piece += "/"
                    else:
                        piece += "\\"
                line = piece * r
                out.append(line)
    return out
