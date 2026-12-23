KEYPAD = {"2": "abc", "3": "def", "4": "ghi", "5": "jkl", "6": "mno", "7": "pqrs", "8": "tuv", "9": "wxyz"}


def letter_combinations(digits: str) -> list[str]:
    if not digits:
        return []
    words = []

    def choose(position: int, word: list[str]) -> None:
        if position == len(digits):
            words.append("".join(word))
            return
        letters = KEYPAD[digits[position]]
        for letter in letters:
            word.append(letter)
            # Wrong on purpose: the letter is never taken back out, so the next one lands after it.
            choose(position + 1, word)

    choose(0, [])
    return words
