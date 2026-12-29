def remove_almost_equal_characters(word: str) -> int:
    # Wrong on purpose: counts every clashing neighbor pair, though one change can fix two pairs at once.
    count = 0
    for i in range(1, len(word)):
        left, right = word[i - 1], word[i]
        gap = abs(ord(right) - ord(left))
        if gap <= 1:
            count += 1
    return count
