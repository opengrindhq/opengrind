def reverse_words(s):
    words = []
    i = len(s) - 1
    while i >= 0:
        if s[i] == " ":
            i -= 1
            continue
        j = i
        while j >= 0 and s[j] != " ":
            j -= 1
        start = j + 1  # j stopped on the space before the word, or at -1
        word = s[start:i + 1]
        words.append(word)
        i = j
    return " ".join(words)
