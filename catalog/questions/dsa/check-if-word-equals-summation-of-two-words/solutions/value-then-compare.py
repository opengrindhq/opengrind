def is_sum_equal(first_word: str, second_word: str, target_word: str) -> bool:
    def value(word: str) -> int:
        number = 0
        for letter in word:
            number = number * 10 + (ord(letter) - ord("a"))
        return number

    return value(first_word) + value(second_word) == value(target_word)
