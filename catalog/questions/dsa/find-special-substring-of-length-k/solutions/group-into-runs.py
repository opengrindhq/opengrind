def has_special_substring(s: str, k: int) -> bool:
    start = 0
    for i in range(1, len(s) + 1):
        if i == len(s) or s[i] != s[start]:
            length = i - start
            if length == k:
                return True
            start = i
    return False
