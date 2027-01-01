def number_of_special_chars(word: str) -> int:
    # Wrong on purpose: adds one for every lowercase copy, not one for each letter.
    count = 0
    for c in word:
        if c.islower() and c.upper() in word:
            count += 1
    return count
