def alphabet_board_path(target: str) -> str:
    out = []
    r = c = 0
    for ch in target:
        tr, tc = divmod(ord(ch) - ord("a"), 5)
        rows, cols = abs(tr - r), abs(tc - c)
        vert = ("D" if tr > r else "U") * rows
        horiz = ("R" if tc > c else "L") * cols
        # z is alone in the sixth row under the first column, so reach its column before going down.
        route = horiz + vert if tr == 5 else vert + horiz
        out.append(route + "!")
        r, c = tr, tc
    return "".join(out)
