def remove_all_occurrences(s: str, x: str) -> str:
    # Wrong on purpose: once one copy of x is left out, every later copy is kept.
    kept = []
    removed = 0
    for ch in s:
        if removed == 0 and ch == x:
            removed += 1
        else:
            kept.append(ch)
    return ''.join(kept)
