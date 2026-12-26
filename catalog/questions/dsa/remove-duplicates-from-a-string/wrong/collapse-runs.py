def remove_duplicates(s: str) -> str:
    # Wrong on purpose: removes a letter only when it equals the last letter kept.
    out = []
    for ch in s:
        if not out or out[-1] != ch:
            out.append(ch)
    return "".join(out)
