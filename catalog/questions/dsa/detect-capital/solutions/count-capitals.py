def detect_capital_use(word):
    capitals = sum(1 for ch in word if ch.isupper())
    if capitals == 0 or capitals == len(word):
        return True
    return capitals == 1 and word[0].isupper()
