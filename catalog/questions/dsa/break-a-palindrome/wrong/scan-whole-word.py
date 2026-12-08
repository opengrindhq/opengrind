def break_palindrome(palindrome: str) -> str:
    # Wrong on purpose: scans the whole word, not just the first half, for the first letter that is not a.
    n = len(palindrome)
    if n == 1:
        return ""
    letters = list(palindrome)
    for i in range(n):
        if letters[i] != "a":
            letters[i] = "a"
            return "".join(letters)
    letters[-1] = "b"
    return "".join(letters)
