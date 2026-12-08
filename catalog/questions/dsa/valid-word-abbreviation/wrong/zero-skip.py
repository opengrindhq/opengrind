def valid_word_abbreviation(word, abbr):
    # Wrong on purpose: a count of zero skips nothing and is accepted.
    i = 0
    j = 0
    while j < len(abbr):
        if abbr[j].isdigit():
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
