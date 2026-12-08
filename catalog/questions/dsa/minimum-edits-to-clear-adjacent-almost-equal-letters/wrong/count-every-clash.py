def remove_almost_equal_characters(word: str) -> int:
    # Wrong on purpose: counts every clashing neighbor pair, though one change can fix two pairs at once.
    return sum(1 for i in range(1, len(word)) if abs(ord(word[i]) - ord(word[i - 1])) <= 1)
