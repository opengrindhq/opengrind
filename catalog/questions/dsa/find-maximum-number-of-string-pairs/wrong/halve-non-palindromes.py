def maximum_number_of_string_pairs(words: list[str]) -> int:
    # Wrong on purpose: assumes every word that is not a palindrome has a partner, and halves their number.
    return sum(1 for word in words if word[0] != word[1]) // 2
