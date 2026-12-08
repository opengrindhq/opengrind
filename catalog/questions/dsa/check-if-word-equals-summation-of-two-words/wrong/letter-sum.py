def is_sum_equal(first_word: str, second_word: str, target_word: str) -> bool:
    # Wrong on purpose: adds up the letter values and forgets their positions.
    def letter_total(word: str) -> int:
        return sum(ord(letter) - ord("a") for letter in word)

    return letter_total(first_word) + letter_total(second_word) == letter_total(target_word)
