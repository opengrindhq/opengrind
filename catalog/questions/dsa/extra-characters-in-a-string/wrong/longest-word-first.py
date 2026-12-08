def min_extra_char(s, dictionary):
    # Wrong on purpose: at each position it takes the longest word that starts there, and never looks back.
    words = set(dictionary)
    extra = 0
    i = 0
    while i < len(s):
        match = 0
        for end in range(i + 1, len(s) + 1):
            if s[i:end] in words:
                match = end - i
        if match:
            i += match
        else:
            extra += 1
            i += 1
    return extra
