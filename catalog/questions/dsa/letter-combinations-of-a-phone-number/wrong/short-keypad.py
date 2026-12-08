KEYPAD = {"2": "abc", "3": "def", "4": "ghi", "5": "jkl", "6": "mno", "7": "pqr", "8": "tuv", "9": "wxy"}


def letter_combinations(digits: str) -> list[str]:
    # Wrong on purpose: the keys for 7 and 9 are typed in with their last letter missing.
    if not digits:
        return []
    words = [""]
    for digit in digits:
        words = [word + letter for word in words for letter in KEYPAD[digit]]
    return words
