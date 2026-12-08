def min_time_to_restore(word: str, k: int) -> int:
    n = len(word)
    # fail[i]: length of the longest proper prefix of word[:i + 1] that is also a suffix of it.
    fail = [0] * n
    for i in range(1, n):
        j = fail[i - 1]
        while j and word[i] != word[j]:
            j = fail[j - 1]
        if word[i] == word[j]:
            j += 1
        fail[i] = j
    # The longest overlap that divides evenly gives the fastest return.
    overlap = fail[n - 1]
    while overlap:
        if (n - overlap) % k == 0:
            return (n - overlap) // k
        overlap = fail[overlap - 1]
    return (n + k - 1) // k
