def draw_diamonds(cases: list[list[int]]) -> list[str]:
    out = []
    for r, c, s in cases:
        page = []
        for y in range(r * 2 * s):
            page.append(["e"] * (c * 2 * s))
        for row in range(r):
            for cell in range(c):
                top = row * 2 * s
                left = cell * 2 * s
                for k in range(s):
                    upper = top + k
                    upper_left = left + s - 1 - k
                    upper_right = left + s + k
                    page[upper][upper_left] = "/"
                    page[upper][upper_right] = "\\"
                    for x in range(upper_left + 1, upper_right):
                        page[upper][x] = "o"
                    lower = top + s + k
                    lower_left = left + k
                    lower_right = left + 2 * s - 1 - k
                    page[lower][lower_left] = "\\"
                    page[lower][lower_right] = "/"
                    for x in range(lower_left + 1, lower_right):
                        page[lower][x] = "o"
        for line in page:
            out.append("".join(line))
    return out
