def number_of_special_chars(word: str) -> int:
    lowers = set()
    uppers = set()
    for c in word:
        if c.islower():
            lowers.add(c)
        else:
            uppers.add(c.lower())
    return len(lowers & uppers)
