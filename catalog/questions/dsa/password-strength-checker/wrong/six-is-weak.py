def check_passwords(passwords: list[str], common_words: list[str]) -> list[str]:
    # Wrong on purpose: a six-character password counts as too short.
    lower = "abcdefghijklmnopqrstuvwxyz"
    upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    digits = "0123456789"
    result = []
    for pw in passwords:
        weak = (len(pw) <= 6
                or all(c in digits for c in pw)
                or all(c in lower for c in pw)
                or all(c in upper for c in pw)
                or any(word in pw for word in common_words))
        result.append("weak" if weak else "strong")
    return result
