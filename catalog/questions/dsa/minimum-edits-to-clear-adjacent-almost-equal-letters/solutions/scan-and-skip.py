def remove_almost_equal_characters(word: str) -> int:
    count = 0
    i = 1
    while i < len(word):
        if abs(ord(word[i]) - ord(word[i - 1])) <= 1:
            # Change this letter to one that clashes with neither neighbor. The letter after it is then
            # compared with the untouched letter beside it, so the next position starts fresh.
            count += 1
            i += 2
        else:
            i += 1
    return count
