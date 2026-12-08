def make_good(s: str) -> str:
    kept = []
    for ch in s:
        if kept and kept[-1] != ch and kept[-1].lower() == ch.lower():
            kept.pop()
        else:
            kept.append(ch)
    return "".join(kept)
