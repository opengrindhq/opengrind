def break_palindrome(palindrome: str) -> str:
    # Wrong on purpose: when the first half is all a, the "change" to the last letter keeps it a.
    n = len(palindrome)
    if n == 1:
        return ""
    letters = list(palindrome)
    for i in range(n // 2):
        if letters[i] != "a":
            letters[i] = "a"
            return "".join(letters)
    letters[-1] = "a"
    return "".join(letters)
