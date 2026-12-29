def letter_mask(word: str) -> int:
    mask = 0
    for ch in word:
        mask |= 1 << (ord(ch) - ord("a"))
    return mask


def word_count(start_words: list[str], target_words: list[str]) -> int:
    starts = set()
    for word in start_words:
        mask = letter_mask(word)
        starts.add(mask)
    count = 0
    for word in target_words:
        mask = letter_mask(word)
        for ch in word:
            bit = 1 << (ord(ch) - ord("a"))
            rest = mask ^ bit
            if rest in starts:
                count += 1
                break
    return count
