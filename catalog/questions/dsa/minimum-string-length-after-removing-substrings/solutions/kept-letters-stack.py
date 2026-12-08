def min_length(s: str) -> int:
    kept = []
    for ch in s:
        if kept and kept[-1] + ch in ("AB", "CD"):
            kept.pop()
        else:
            kept.append(ch)
    return len(kept)
