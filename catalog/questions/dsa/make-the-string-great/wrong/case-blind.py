def make_good(s: str) -> str:
    # Wrong on purpose: equal letters in the same case are removed too.
    kept = []
    for ch in s:
        if kept and kept[-1].lower() == ch.lower():
            kept.pop()
        else:
            kept.append(ch)
    return "".join(kept)
