def detect_capital_use(word):
    # Wrong on purpose: insists on a capital first letter and lower case after it.
    return word[0].isupper() and word[1:].islower()
