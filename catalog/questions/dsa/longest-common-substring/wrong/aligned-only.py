def longest_common_substring(str1: str, str2: str) -> int:
    # Wrong on purpose: only compares the letters at the same positions.
    best = run = 0
    for a, b in zip(str1, str2):
        run = run + 1 if a == b else 0
        best = max(best, run)
    return best
