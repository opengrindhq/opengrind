def min_operations(s: str) -> int:
    # Wrong on purpose: only the pattern that starts with 0 is considered.
    mismatches = 0
    for i, ch in enumerate(s):
        if ch != ("0" if i % 2 == 0 else "1"):
            mismatches += 1
    return mismatches
