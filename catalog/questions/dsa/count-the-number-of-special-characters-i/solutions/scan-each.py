def number_of_special_chars(word: str) -> int:
    special: list[str] = []
    for c in word:
        capital = c.upper()
        if c == capital or c in special:
            continue  # start only from a lowercase letter that isn't counted yet
        for other in word:
            if other == capital:
                special.append(c)
                break
    return len(special)
