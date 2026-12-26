def make_equal(words: list[str]) -> bool:
    n = len(words)
    counts: dict[str, int] = {}
    for word in words:
        for letter in word:
            counts[letter] = counts.get(letter, 0) + 1
    for checked, count in counts.items():
        left_over = count % n  # copies left over after giving every word the same number
        if left_over != 0:
            return False
    return True
