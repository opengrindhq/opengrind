def draw_diamonds(cases: list[list[int]]) -> list[str]:
    out = []
    for r, c, s in cases:
        edge = s - 1
        for row in range(r):
            for i in range(2 * s):
                dy = s - 1 - i if i < s else i - s
                line = []
                for cell in range(c):
                    for j in range(2 * s):
                        dx = s - 1 - j if j < s else j - s
                        d = dy + dx
                        if d < edge:
                            line.append("o")
                        elif d > edge:
                            line.append("e")
                        elif (i < s) == (j < s):
                            line.append("/")
                        else:
                            line.append("\\")
                out.append("".join(line))
    return out
