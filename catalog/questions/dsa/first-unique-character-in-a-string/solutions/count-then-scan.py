def first_uniq_char(s):
    counts = [0] * 26  # one slot for each letter, a to z
    for letter in s:
        slot = ord(letter) - ord("a")
        counts[slot] += 1
    for i, letter in enumerate(s):
        slot = ord(letter) - ord("a")
        if counts[slot] == 1:
            return i  # the first position whose letter is there once
    return -1
