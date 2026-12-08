def min_distance(word1: str, word2: str) -> int:
    # Wrong on purpose: on a mismatch, always skips the next letter of the first word.
    i = j = matched = 0
    while i < len(word1) and j < len(word2):
        if word1[i] == word2[j]:
            matched += 1
            i += 1
            j += 1
        else:
            i += 1
    return len(word1) + len(word2) - 2 * matched
