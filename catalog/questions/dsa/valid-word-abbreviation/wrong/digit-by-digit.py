def valid_word_abbreviation(word, abbr):
    # Wrong on purpose: reads each digit as its own count.
    i = 0
    j = 0
    while j < len(abbr):
        c = abbr[j]
        if c.isdigit():
            if c == "0":
                return False
            count = int(c)
            i += count
            j += 1
        else:
            if i >= len(word) or word[i] != c:
                return False
            i += 1
            j += 1
    return i == len(word)
