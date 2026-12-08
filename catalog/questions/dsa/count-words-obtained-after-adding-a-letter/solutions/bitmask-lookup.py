def letter_mask(word: str) -> int:
    mask = 0
    for ch in word:
        mask |= 1 << (ord(ch) - ord("a"))
    return mask


def word_count(start_words: list[str], target_words: list[str]) -> int:
    starts = {letter_mask(word) for word in start_words}
    count = 0
    for word in target_words:
        mask = letter_mask(word)
        for ch in word:
            if (mask ^ (1 << (ord(ch) - ord("a")))) in starts:
                count += 1
                break
    return count
