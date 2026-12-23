def valid_palindrome(s: str) -> bool:
    if s == s[::-1]:
        return True
    for i in range(len(s)):
        rest = s[:i] + s[i + 1:]
        backwards = rest[::-1]
        if rest == backwards:
            return True
    return False
