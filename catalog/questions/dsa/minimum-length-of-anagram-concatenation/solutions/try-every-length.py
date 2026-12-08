def min_anagram_length(s):
    n = len(s)
    for length in range(1, n + 1):
        if n % length:
            continue
        # Sort each piece and compare it with the sorted first piece.
        first = sorted(s[:length])
        if all(sorted(s[i:i + length]) == first for i in range(length, n, length)):
            return length
    return n
