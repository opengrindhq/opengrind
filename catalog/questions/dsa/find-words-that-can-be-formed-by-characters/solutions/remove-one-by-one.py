def count_characters(words, chars):
    total = 0
    for word in words:
        pool = list(chars)  # every word starts with all the letters again
        spelled = True
        for letter in word:
            if letter in pool:
                pool.remove(letter)  # used: it can't serve this word twice
            else:
                spelled = False  # no copy of this letter is left
                break
        if spelled:
            total += len(word)
    return total
