def valid_word_abbreviation(word, abbr):
    i = 0
    j = 0
    while j < len(abbr):
        c = abbr[j]
        if c.isdigit():
            if c == "0":
                return False
            start = j
            while j < len(abbr) and abbr[j].isdigit():
                j += 1
            count = int(abbr[start:j])
            i += count
        else:
            if i >= len(word) or word[i] != c:
                return False
            i += 1
            j += 1
    return i == len(word)
