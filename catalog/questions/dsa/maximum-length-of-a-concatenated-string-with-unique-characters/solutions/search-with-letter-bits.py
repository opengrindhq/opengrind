def max_length(arr: list[str]) -> int:
    # Keep the words that repeat no letter, each with its letters as one flag per bit.
    words = []
    flags = []
    for w in arr:
        bits = 0
        ok = True
        for ch in w:
            bit = 1 << (ord(ch) - ord("a"))
            if bits & bit:
                ok = False
                break
            bits |= bit
        if ok:
            words.append(w)
            flags.append(bits)

    best = 0

    def search(start: int, used: int, total: int) -> None:
        nonlocal best
        best = max(best, total)
        for j in range(start, len(words)):
            bits = flags[j]
            length = len(words[j])
            joined = total + length
            clash = used & bits  # the letters this word shares with the words taken
            if clash == 0:
                search(j + 1, used | bits, joined)

    search(0, 0, 0)
    return best
