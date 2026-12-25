def break_palindrome(palindrome: str) -> str:
    n = len(palindrome)
    if n == 1:
        return ""

    def is_palindrome(text: str) -> bool:
        return text == text[::-1]

    best = None
    for i in range(n):
        # The smallest valid word that a change at position i can give.
        here = None
        for letter in "abcdefghijklmnopqrstuvwxyz":
            if letter == palindrome[i]:
                continue
            candidate = palindrome[:i] + letter + palindrome[i + 1:]
            if not is_palindrome(candidate) and (here is None or candidate < here):
                here = candidate
        if here is not None and (best is None or here < best):
            best = here
    return best if best is not None else ""
