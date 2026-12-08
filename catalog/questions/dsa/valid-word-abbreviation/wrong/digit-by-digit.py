def valid_word_abbreviation(word, abbr):
    # Wrong on purpose: reads each digit as its own count.
    i = 0
    j = 0
    while j < len(abbr):
        if abbr[j].isdigit():
            if abbr[j] == "0":
                return False
            i += int(abbr[j])
            j += 1
        else:
            if i >= len(word) or word[i] != abbr[j]:
                return False
            i += 1
            j += 1
    return i == len(word)
