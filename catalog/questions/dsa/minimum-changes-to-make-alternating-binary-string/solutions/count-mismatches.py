def min_operations(s: str) -> int:
    # Count the characters that differ from the pattern starting with 0. The pattern starting with 1
    # differs at every other position, so its count is the length minus this one.
    mismatches = 0
    for i, ch in enumerate(s):
        expected = "0" if i % 2 == 0 else "1"
        if ch != expected:
            mismatches += 1
    return min(mismatches, len(s) - mismatches)
