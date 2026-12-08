def max_length(arr):
    # Each usable word becomes (its letters as flags, its length).
    words = []
    for w in arr:
        bits = 0
        ok = True
        for ch in w:
            bit = 1 << (ord(ch) - 97)
            if bits & bit:
                ok = False
                break
            bits |= bit
        if ok:
            words.append((bits, len(w)))

    best = 0

    def search(start, used, total):
        nonlocal best
        best = max(best, total)
        for j in range(start, len(words)):
            bits, length = words[j]
            if used & bits == 0:
                search(j + 1, used | bits, total + length)

    search(0, 0, 0)
    return best
