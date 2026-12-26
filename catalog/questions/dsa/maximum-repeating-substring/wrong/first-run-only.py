def max_repeating(sequence: str, word: str) -> int:
    # Wrong: counts only the run of copies that starts at the first copy
    idx = sequence.find(word)
    if idx == -1:
        return 0
    k = 0
    m = len(word)
    while idx <= len(sequence) - m and sequence[idx : idx + m] == word:
        k += 1
        idx += m
    return k
