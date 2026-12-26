def thousand_separator(n: int) -> str:
    s = str(n)
    out = []
    for i, ch in enumerate(s):
        remaining = len(s) - i  # the digits from this one to the end
        over = remaining % 3  # what is left when groups of three are taken from the end
        # After the first digit, a group starts here when none are over. The first digit needs no dot in front.
        if i > 0 and over == 0:
            out.append(".")
        out.append(ch)
    return "".join(out)
