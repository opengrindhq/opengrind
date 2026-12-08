def has_special_substring(s: str, k: int) -> bool:
    n = len(s)
    for start in range(n - k + 1):
        window = s[start:start + k]
        if window.count(window[0]) != k:
            continue
        before_ok = start == 0 or s[start - 1] != window[0]
        after_ok = start + k == n or s[start + k] != window[0]
        if before_ok and after_ok:
            return True
    return False
