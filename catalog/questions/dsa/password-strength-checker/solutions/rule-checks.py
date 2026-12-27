LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
DIGITS = "0123456789"


def only_from(text: str, kind: str) -> bool:
    for at in range(len(text)):
        if text[at] not in kind:
            return False  # one character of another kind is enough
    return True


def check_passwords(passwords: list[str], common_words: list[str]) -> list[str]:
    result = []
    for pw in passwords:
        too_short = len(pw) < 6
        all_digits = only_from(pw, DIGITS)
        all_lower = only_from(pw, LOWER)
        all_upper = only_from(pw, UPPER)
        has_word = False
        for word in common_words:
            start = pw.find(word)  # where the word begins, or -1
            if start >= 0:
                has_word = True
                break
        weak = too_short or all_digits or all_lower or all_upper or has_word
        result.append("weak" if weak else "strong")
    return result
