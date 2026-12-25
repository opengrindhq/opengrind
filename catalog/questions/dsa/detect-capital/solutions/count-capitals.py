def detect_capital_use(word):
    capitals = 0
    for letter in word:
        if letter.isupper():
            capitals += 1
    if capitals == 0 or capitals == len(word):
        return True
    return capitals == 1 and word[0].isupper()
