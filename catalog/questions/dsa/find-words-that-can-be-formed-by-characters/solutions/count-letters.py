def count_characters(words, chars):
    available = {}  # how many of each letter chars has
    for letter in chars:
        available[letter] = available.get(letter, 0) + 1
    total = 0
    for word in words:
        needed = {}  # how many of each letter this word uses
        for letter in word:
            needed[letter] = needed.get(letter, 0) + 1
        spelled = True
        for letter, count in needed.items():
            has = available.get(letter, 0)
            if count > has:
                spelled = False
                break
        if spelled:
            total += len(word)
    return total
