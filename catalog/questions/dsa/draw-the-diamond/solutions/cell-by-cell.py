def draw_diamonds(cases: list[list[int]]) -> list[str]:
    def cell_char(i: int, j: int, s: int) -> str:
        dy = s - 1 - i if i < s else i - s
        dx = s - 1 - j if j < s else j - s
        d = dy + dx
        if d < s - 1:
            return "o"
        if d > s - 1:
            return "e"
        if i < s:
            return "/" if j < s else "\\"
        return "\\" if j < s else "/"

    out = []
    for r, c, s in cases:
        for _ in range(r):
            for i in range(2 * s):
                out.append("".join(cell_char(i, j, s) for _ in range(c) for j in range(2 * s)))
    return out
