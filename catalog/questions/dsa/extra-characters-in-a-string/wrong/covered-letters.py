def min_extra_char(s, dictionary):
    # Wrong on purpose: marks every letter inside any match, even matches that overlap, then counts the unmarked ones.
    covered = [False] * len(s)
    for word in dictionary:
        start = s.find(word)
        while start != -1:
            for k in range(start, start + len(word)):
                covered[k] = True
            start = s.find(word, start + 1)
    return covered.count(False)
