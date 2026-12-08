def valid_word_abbreviation(word, abbr):
    i = 0
    j = 0
    while j < len(abbr):
        if abbr[j].isdigit():
            if abbr[j] == "0":
                return False
            start = j
            while j < len(abbr) and abbr[j].isdigit():
                j += 1
            i += int(abbr[start:j])
        else:
            if i >= len(word) or word[i] != abbr[j]:
                return False
            i += 1
            j += 1
    return i == len(word)
