def remove_all_occurrences(s: str, x: str) -> str:
    kept = []
    for ch in s:
        if ch != x:
            kept.append(ch)
    return ''.join(kept)
