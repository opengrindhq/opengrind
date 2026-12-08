def count_characters(words, chars):
    total = 0
    for word in words:
        pool = list(chars)
        spelled = True
        for letter in word:
            if letter in pool:
                pool.remove(letter)
            else:
                spelled = False
                break
        if spelled:
            total += len(word)
    return total
