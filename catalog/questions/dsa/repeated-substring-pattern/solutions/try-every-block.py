def repeated_substring_pattern(s: str) -> bool:
    n = len(s)
    for k in range(1, n // 2 + 1):
        if n % k == 0 and all(s[i] == s[i - k] for i in range(k, n)):
            return True
    return False
