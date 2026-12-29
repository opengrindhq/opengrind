def remove_almost_equal_characters(word: str) -> int:
    count = 0
    i = 1
    while i < len(word):
        left, right = word[i - 1], word[i]
        gap = abs(ord(right) - ord(left))
        if gap <= 1:
            # Change the right letter to one that clashes with neither neighbor. That settles the pair
            # after it too, so the next pair to check starts at the untouched letter beyond.
            count += 1
            i += 2
        else:
            i += 1
    return count
