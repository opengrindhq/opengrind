def remove_duplicates(s: str) -> str:
    # Wrong on purpose: drops a letter only when it repeats the letter just before it.
    out = []
    for ch in s:
        if not out or out[-1] != ch:
            out.append(ch)
    return "".join(out)
