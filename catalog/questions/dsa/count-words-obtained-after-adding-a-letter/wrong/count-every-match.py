def word_count(start_words: list[str], target_words: list[str]) -> int:
    # Wrong on purpose: counts every letter whose removal gives a start word, so one target can count twice.
    def letter_mask(word):
        mask = 0
        for ch in word:
            mask |= 1 << (ord(ch) - ord("a"))
        return mask

    starts = {letter_mask(word) for word in start_words}
    count = 0
    for word in target_words:
        mask = letter_mask(word)
        for ch in word:
            if (mask ^ (1 << (ord(ch) - ord("a")))) in starts:
                count += 1
    return count
