def string_without_aaa_or_bbb(a: int, b: int) -> str:
    out = []
    while a > 0 or b > 0:
        pick = "a" if a >= b else "b"
        # Two of the same letter already at the end: the next one must be the other letter.
        if len(out) >= 2 and out[-1] == pick and out[-2] == pick:
            pick = "b" if pick == "a" else "a"
        if pick == "a":
            a -= 1
        else:
            b -= 1
        out.append(pick)
    return "".join(out)
