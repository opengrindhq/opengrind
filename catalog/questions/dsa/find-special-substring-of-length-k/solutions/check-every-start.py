def has_special_substring(s: str, k: int) -> bool:
    n = len(s)
    for start in range(n - k + 1):
        end = start + k - 1
        same = 0
        for i in range(start, end + 1):
            if s[i] == s[start]:
                same += 1
        before = s[start - 1] if start > 0 else ""
        after = s[end + 1] if end + 1 < n else ""
        if same == k and before != s[start] and after != s[start]:
            return True
    return False
