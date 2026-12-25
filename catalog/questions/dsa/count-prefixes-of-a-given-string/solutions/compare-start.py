def count_prefixes(words: list[str], s: str) -> int:
    count = 0
    for i in range(len(words)):
        word = words[i]
        # True only when every letter of word agrees with the front of s. A longer word is never a prefix.
        if s.startswith(word):
            count += 1
    return count
