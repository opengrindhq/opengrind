# Wrong on purpose: a word's letters are merged into the flags even when the word repeats one of them.
def max_length(arr):
    words = []
    for w in arr:
        bits = 0
        for ch in w:
            bits |= 1 << (ord(ch) - 97)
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
