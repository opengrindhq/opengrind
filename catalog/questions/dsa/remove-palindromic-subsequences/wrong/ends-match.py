def remove_palindrome_sub(s: str) -> int:
    # Wrong: only compares the first and last characters
    return 1 if s[0] == s[-1] else 2
