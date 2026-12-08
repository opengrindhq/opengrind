def alphabet_board_path(target: str) -> str:
    # Wrong on purpose: always moves up or down first, even when the next letter is z.
    out = []
    r = c = 0
    for ch in target:
        tr, tc = divmod(ord(ch) - ord("a"), 5)
        out.append(("D" if tr > r else "U") * abs(tr - r))
        out.append(("R" if tc > c else "L") * abs(tc - c))
        out.append("!")
        r, c = tr, tc
    return "".join(out)
