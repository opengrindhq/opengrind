def maximum_number_of_string_pairs(words: list[str]) -> int:
    # Wrong on purpose: counts every word whose reverse is in the list. Both words of a pair count, and so does a palindrome.
    pairs = 0
    for word in words:
        reverse = word[::-1]
        if reverse in words:
            pairs += 1
    return pairs
