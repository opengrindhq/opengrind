def max_repeating(sequence: str, word: str) -> int:
    # Wrong: only counts consecutive occurrences starting from the first occurrence
    idx = sequence.find(word)
    if idx == -1:
        return 0
    k = 0
    m = len(word)
    while idx <= len(sequence) - m and sequence[idx : idx + m] == word:
        k += 1
        idx += m
    return k
