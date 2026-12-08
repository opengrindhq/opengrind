def reverse_words(s: str) -> str:
    # Wrong on purpose: the loop stops at position one, so position zero is never read.
    words = []
    i = len(s) - 1
    while i > 0:
        if s[i] == " ":
            i -= 1
            continue
        j = i
        while j > 0 and s[j] != " ":
            j -= 1
        words.append(s[j + 1:i + 1])
        i = j
    return " ".join(words)
