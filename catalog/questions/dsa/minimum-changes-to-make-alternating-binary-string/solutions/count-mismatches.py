def min_operations(s: str) -> int:
    # Count the mismatches with the pattern that starts with 0. The pattern that starts with 1 holds the
    # opposite character at every position, so it mismatches exactly where this one matches.
    mismatches = 0
    for i, ch in enumerate(s):
        expected = "0" if i % 2 == 0 else "1"
        if ch != expected:
            mismatches += 1
    opposite = len(s) - mismatches
    return min(mismatches, opposite)
