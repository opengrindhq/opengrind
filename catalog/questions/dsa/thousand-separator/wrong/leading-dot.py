def thousand_separator(n: int) -> str:
    # Wrong on purpose: the first group gets a dot too, when it is a full one.
    s = str(n)
    out = []
    for i, ch in enumerate(s):
        remaining = len(s) - i
        over = remaining % 3
        if over == 0:
            out.append(".")
        out.append(ch)
    return "".join(out)
