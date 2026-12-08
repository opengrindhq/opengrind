def break_palindrome(palindrome: str) -> str:
    n = len(palindrome)
    if n == 1:
        return ""

    def is_palindrome(text: str) -> bool:
        for i in range(len(text) // 2):
            if text[i] != text[len(text) - 1 - i]:
                return False
        return True

    best = None
    for i in range(n):
        for letter in "abcdefghijklmnopqrstuvwxyz":
            if letter == palindrome[i]:
                continue
            candidate = palindrome[:i] + letter + palindrome[i + 1:]
            if not is_palindrome(candidate) and (best is None or candidate < best):
                best = candidate
    return best if best is not None else ""
