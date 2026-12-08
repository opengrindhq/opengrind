def first_longest_even_word(text: str) -> str:
    # Wrong on purpose: on a tie, the later word replaces the earlier one.
    best = "00"
    best_len = 0
    for word in text.split():
        n = len(word)
        if n % 2 == 0 and n >= best_len:
            best = word
            best_len = n
    return best
