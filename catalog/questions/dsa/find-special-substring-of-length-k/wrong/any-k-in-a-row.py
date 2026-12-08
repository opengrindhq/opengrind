def has_special_substring(s: str, k: int) -> bool:
    # Wrong on purpose: looks for k identical letters in a row and ignores the letters beside them.
    run = 0
    for i, ch in enumerate(s):
        run = run + 1 if i > 0 and ch == s[i - 1] else 1
        if run >= k:
            return True
    return False
