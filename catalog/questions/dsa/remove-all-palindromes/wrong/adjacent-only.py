def min_replacements(s: str) -> int:
    # Wrong on purpose: only compares each letter with the one right before it.
    changes = 0
    prev = ''
    for ch in s:
        if ch == prev:
            changes += 1
            prev = ''
        else:
            prev = ch
    return changes
