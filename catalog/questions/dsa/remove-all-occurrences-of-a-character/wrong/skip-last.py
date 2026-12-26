def remove_all_occurrences(s: str, x: str) -> str:
    # Wrong on purpose: the loop stops one character early, so the last character is always lost.
    kept = []
    for ch in s[:-1]:
        if ch != x:
            kept.append(ch)
    return ''.join(kept)
