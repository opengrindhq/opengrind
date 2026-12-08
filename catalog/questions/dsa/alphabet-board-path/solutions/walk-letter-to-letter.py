def alphabet_board_path(target: str) -> str:
    out = []
    r = c = 0
    for ch in target:
        tr, tc = divmod(ord(ch) - ord("a"), 5)
        vert = ("D" if tr > r else "U") * abs(tr - r)
        horiz = ("R" if tc > c else "L") * abs(tc - c)
        # z is alone in the sixth row under the first column, so reach its column before going down.
        out.append(horiz + vert if tr == 5 else vert + horiz)
        out.append("!")
        r, c = tr, tc
    return "".join(out)
