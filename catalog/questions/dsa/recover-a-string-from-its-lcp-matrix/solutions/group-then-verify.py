def find_the_string(lcp):
    n = len(lcp)
    word = ["?"] * n
    letters = 0
    # A position without a letter gets the smallest unused one, and so does every position that must match it.
    for i in range(n):
        if word[i] == "?":
            if letters == 26:
                return ""
            letter = chr(97 + letters)
            letters += 1
            word[i] = letter
            for j in range(i + 1, n):
                if word[j] == "?" and lcp[i][j] > 0:
                    word[j] = letter
    # Rebuild the table from this word, last row first, and compare every row with the input.
    below = [0] * (n + 1)
    for r in range(n - 1, -1, -1):
        row = [0] * (n + 1)
        for c in range(n - 1, -1, -1):
            if word[r] == word[c]:
                after = below[c + 1]
                shared = after + 1
                row[c] = shared
        if row[:n] != lcp[r]:
            return ""
        below = row
    return "".join(word)
