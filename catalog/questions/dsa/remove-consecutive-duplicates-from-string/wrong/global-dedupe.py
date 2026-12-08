def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: keep each letter only the first time it appears anywhere.
    seen = set()
    kept = []
    for ch in s:
        if ch not in seen:
            seen.add(ch)
            kept.append(ch)
    return ''.join(kept)
