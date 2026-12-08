def number_of_special_chars(word: str) -> int:
    # Wrong on purpose: a letter counts only when its lowercase copy comes before its uppercase copy.
    lowers_so_far = set()
    special = set()
    for c in word:
        if c.islower():
            lowers_so_far.add(c)
        elif c.lower() in lowers_so_far:
            special.add(c.lower())
    return len(special)
