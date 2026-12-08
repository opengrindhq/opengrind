def string_without_aaa_or_bbb(a: int, b: int) -> str:
    # Wrong on purpose: always take the bigger pile and never look at what was written before.
    out = []
    while a > 0 or b > 0:
        if a >= b:
            out.append("a")
            a -= 1
        else:
            out.append("b")
            b -= 1
    return "".join(out)
