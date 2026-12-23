def first_uniq_char(s):
    for i, letter in enumerate(s):
        count = s.count(letter)  # reads the whole string
        if count == 1:
            return i
    return -1
