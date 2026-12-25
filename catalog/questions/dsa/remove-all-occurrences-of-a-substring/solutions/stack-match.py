def remove_occurrences(s: str, part: str) -> str:
    out = []
    m = len(part)
    for ch in s:
        out.append(ch)
        # A copy is complete only when its last letter lands, so look at the top m letters (or all, if fewer).
        top = "".join(out[-m:])
        if top == part:
            del out[-m:]
    return "".join(out)
