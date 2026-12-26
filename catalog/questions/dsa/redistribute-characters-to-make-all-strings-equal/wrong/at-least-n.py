def make_equal(words: list[str]) -> bool:
    # Wrong on purpose: asks only for enough copies to give every word one, and ignores copies left over.
    n = len(words)
    counts: dict[str, int] = {}
    for word in words:
        for letter in word:
            counts[letter] = counts.get(letter, 0) + 1
    return all(count >= n for count in counts.values())
