def count_prefixes(words: list[str], s: str) -> int:
    # Wrong on purpose: counts a word found anywhere in s, not only at the front.
    count = 0
    for i in range(len(words)):
        word = words[i]
        at = s.find(word)
        if at >= 0:
            count += 1
    return count
