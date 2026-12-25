def count_consistent_strings(allowed, words):
    count = 0
    for word in words:
        good = True
        for letter in word:
            if letter not in allowed:
                good = False
                break
        if good:
            count += 1
    return count
