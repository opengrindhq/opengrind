def min_anagram_length(s):
    n = len(s)
    for length in range(1, n + 1):
        if n % length:
            continue
        # Sort each piece and compare it with the sorted first piece.
        first = sorted(s[:length])
        ok = True
        for start in range(length, n, length):
            piece = sorted(s[start:start + length])
            if piece != first:
                ok = False
                break
        if ok:
            return length
    return n
