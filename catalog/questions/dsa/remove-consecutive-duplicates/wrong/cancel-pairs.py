def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: remove both letters of an equal pair, where the task keeps one.
    kept = []
    for ch in s:
        if kept and kept[-1] == ch:
            kept.pop()
        else:
            kept.append(ch)
    return "".join(kept)
