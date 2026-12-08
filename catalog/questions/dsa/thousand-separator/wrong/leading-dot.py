def thousand_separator(n: int) -> str:
    # Wrong on purpose: the dot check has no guard for the first digit.
    s = str(n)
    out = []
    for i, ch in enumerate(s):
        if (len(s) - i) % 3 == 0:
            out.append(".")
        out.append(ch)
    return "".join(out)
