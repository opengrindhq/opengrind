def number_of_special_chars(word: str) -> int:
    lowers = set()
    uppers = set()
    for c in word:
        letter = c.lower()
        if c.islower():
            lowers.add(letter)
        else:
            uppers.add(letter)
    special = lowers & uppers
    return len(special)
