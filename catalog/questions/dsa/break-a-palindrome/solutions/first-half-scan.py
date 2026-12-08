def break_palindrome(palindrome: str) -> str:
    n = len(palindrome)
    if n == 1:
        return ""
    letters = list(palindrome)
    # The first letter in the first half that is not a: changing it makes the word smaller at the earliest spot.
    for i in range(n // 2):
        if letters[i] != "a":
            letters[i] = "a"
            return "".join(letters)
    # Every letter in the first half is a, so the only change that works is at the end.
    letters[-1] = "b"
    return "".join(letters)
