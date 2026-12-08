def thousand_separator(n: int) -> str:
    s = str(n)
    out = []
    for i, ch in enumerate(s):
        # A dot goes before a digit when the digits from there to the end are a multiple of three, except at the front.
        if i > 0 and (len(s) - i) % 3 == 0:
            out.append(".")
        out.append(ch)
    return "".join(out)
